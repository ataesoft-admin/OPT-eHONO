# Documentation technique — eHONO

Portail fournisseurs pour la gestion des factures, intégré à la plateforme Avanteam.

---

## Table des matières

1. [Vue d'ensemble](#vue-densemble)
2. [Stack technique](#stack-technique)
3. [Architecture](#architecture)
4. [Structure du projet](#structure-du-projet)
5. [Configuration](#configuration)
6. [Authentification](#authentification)
7. [Gestion de session](#gestion-de-session)
8. [Intégration Avanteam](#intégration-avanteam)
9. [Modèles de données](#modèles-de-données)
10. [Services](#services)
11. [Composants Blazor](#composants-blazor)
12. [Localisation](#localisation)
13. [Déploiement Docker](#déploiement-docker)
14. [Flux applicatifs](#flux-applicatifs)

---

## Vue d'ensemble

**eHONO** est un portail web Blazor Server permettant aux fournisseurs de soumettre et suivre leurs factures. Il s'appuie sur la plateforme **Avanteam** comme système de gestion documentaire backend : toutes les données métier (utilisateurs, factures, fichiers, listes de référence) transitent par l'API HTTP d'Avanteam ; aucune donnée métier n'est stockée localement.

**Sociétés supportées** : OPT, ONATi, FareRata (sélectionnées sur la page d'accueil).

---

## Stack technique

| Composant | Technologie |
|---|---|
| Framework | .NET 10 / ASP.NET Core |
| UI | Blazor Server (Interactive Server Components) |
| ORM | Entity Framework Core 10 (Identity uniquement) |
| Base locale | LiteDB 6.0 (sessions) |
| Identité | ASP.NET Core Identity + stores personnalisés |
| Email | Custom `IEmailSender` via Avanteam |
| Localisation | `IStringLocalizer` + fichiers `.resx` (FR/EN) |
| Conteneurisation | Docker (.NET 10 ASP.NET runtime) |

**Packages NuGet** :

```xml
<PackageReference Include="LiteDB" Version="6.0.0-prerelease.55" />
<PackageReference Include="Microsoft.AspNetCore.Identity.EntityFrameworkCore" Version="10.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="10.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="10.0.0" />
<PackageReference Include="Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore" Version="10.0.0" />
```

---

## Architecture

```
┌─────────────────────────────────────────────────────┐
│                   Navigateur client                 │
└────────────────────────┬────────────────────────────┘
                         │ SignalR (Blazor Server)
┌────────────────────────▼────────────────────────────┐
│               ASP.NET Core / Blazor Server          │
│  ┌─────────────┐  ┌──────────────┐  ┌────────────┐  │
│  │  Components │  │   Services   │  │  Identity  │  │
│  │  (Razor)    │  │  (DI Scoped) │  │  (Custom)  │  │
│  └──────┬──────┘  └──────┬───────┘  └─────┬──────┘  │
│         └────────────────┴────────────────┘         │
│                          │                          │
│  ┌────────────────────────▼─────────────────────┐   │
│  │           AppQueryService (HTTP)             │   │
│  └────────────────────────┬─────────────────────┘   │
└───────────────────────────┼─────────────────────────┘
                            │ HTTP + Token Auth
┌───────────────────────────▼─────────────────────────┐
│              Avanteam External Portal               │
│   (utilisateurs, factures, fichiers, listes)        │
└─────────────────────────────────────────────────────┘

Stockage local :
  session.db (LiteDB) — paramètres de session uniquement
```

**Principe clé** : l'application est stateless vis-à-vis des données métier. LiteDB ne stocke que les paramètres de session (GUID ↔ clé/valeur). Toute autre donnée provient d'Avanteam.

---

## Structure du projet

```
eHONO/
├── ApsWeb/                    # Modèles de l'API Avanteam
│   ├── ApsDoc.cs              # Document / facture
│   ├── ApsField.cs            # Champ de formulaire
│   ├── ApsFile.cs             # Métadonnées de fichier
│   ├── ApsKeyValue.cs         # Paire clé-valeur
│   ├── ApsResponse.cs         # Réponse du portail
│   ├── ApsTable.cs            # Tableau de données
│   ├── ApsAction.cs
│   ├── ApsUploadedFileInfo.cs
│   └── ApsConnexionString.cs  # Parseur de chaîne de connexion
├── Components/
│   ├── Account/               # Pages Identity (login, reset, ...)
│   │   ├── Pages/
│   │   └── Shared/
│   ├── Layout/
│   │   ├── MainLayout.razor
│   │   ├── NavMenu.razor
│   │   ├── HeaderCompany.razor
│   │   ├── LanguageSwitcher.razor
│   │   ├── LoginDisplay.razor
│   │   └── SessionGuard.razor
│   ├── Pages/
│   │   ├── Home.razor
│   │   ├── ConnexionHelp.razor
│   │   ├── Error.razor
│   │   └── Factures/
│   │       ├── GridFactures.razor
│   │       ├── CreateFacture.razor
│   │       ├── EditFacture.razor
│   │       └── ViewFacture.razor
│   ├── Grid/
│   │   └── GridColumn.cs
│   ├── DataGrid.razor
│   ├── DynamicFormWithPresentation.razor
│   ├── App.razor
│   └── Routes.razor
├── Data/
│   ├── ApplicationDbContext.cs
│   ├── ApplicationUser.cs
│   ├── AvanteamRole.cs
│   ├── CustomSignInManager.cs
│   ├── UserStore.cs
│   ├── RoleStore.cs
│   ├── ApsConnexionString.cs
│   ├── ApsFileToField.cs
│   └── Migrations/
├── Models/
│   ├── FactureModel.cs
│   ├── FactureView.cs
│   ├── FormConfig.cs
│   ├── FormData.cs
│   ├── PresentationConfig.cs
│   └── SessionParameter.cs
├── Services/
│   ├── AppQueryService.cs
│   ├── IAppQueryService.cs
│   ├── FactureService.cs
│   ├── FormConfigService.cs
│   ├── UserSession.cs
│   ├── SessionStorageService.cs
│   ├── SessionIdService.cs
│   └── ApsEmailSender.cs
├── Tools/
│   ├── ApsString.cs
│   └── ApsTools.cs
├── Resources/
│   ├── SharedResource.resx
│   ├── SharedResource.en.resx
│   ├── Login.fr.resx
│   └── Login.en.resx
├── wwwroot/
│   ├── images/
│   └── lib/               # Bootstrap + librairies front
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
├── Dockerfile
└── session.db             # Base LiteDB (runtime)
```

---

## Configuration

### `appsettings.json`

```json
{
  "ConnectionStrings": {
    "LocalDB": "Filename=session.db;Connection=shared",
    "AvanteamConnection_OPT":      "Url=...;Token=...",
    "AvanteamConnection_FareRata": "Url=...;Token=...",
    "AvanteamConnection_ONATi":    "Url=...;Token=..."
  }
}
```

- **LocalDB** : LiteDB en mode partagé, fichier `session.db` local.
- **AvanteamConnection_\*** : Une entrée par société/environnement. Chaque entrée contient l'URL du portail Avanteam et un token d'authentification. Le nom de la connexion active est déterminé dynamiquement selon la société sélectionnée par l'utilisateur.

### `launchSettings.json`

Deux profils : `http` (port 5000) et `https` (port 7001) pour le développement local.

---

## Authentification

### Flux de connexion

```
Navigateur → Login.razor → CustomSignInManager.CheckPasswordSignInAsync()
                                    │
                                    ▼
                         AppQueryService.LoginAsync()
                              (HTTP POST vers Avanteam)
                                    │
                           Avanteam valide les credentials
                                    │
                         retourne PasswordHash (token)
                                    │
                         Identity crée le cookie de session
```

### Composants clés

| Classe | Rôle |
|---|---|
| `ApplicationUser` | Étend `IdentityUser`, ajoute `DisplayName` |
| `AvanteamRole` | Rôle custom (Id, Name, NormalizedName) |
| `UserStore` | `IUserStore` — délègue les lectures à `AppQueryService` |
| `RoleStore` | `IRoleStore` — opérations minimales |
| `CustomSignInManager` | Override `CheckPasswordSignInAsync` → appel Avanteam |
| `ApplicationDbContext` | `IdentityDbContext` pour le schéma EF Core Identity |

**Important** : les opérations write du `UserStore` (Create, Update, Delete) retournent `IdentityResult.Success` sans persistance locale. Les utilisateurs sont gérés entièrement côté Avanteam.

### Politique de mot de passe

- Longueur minimale : 6 caractères
- Exige : chiffre, minuscule, majuscule, caractère non alphanumérique
- Unicité de l'email requise

### Cookies de session

- Nom : `.MyApp.Session`
- Timeout d'inactivité : 30 minutes
- HTTP-only, Secure (toujours en production)

---

## Gestion de session

### Architecture

```
SessionIdService         → génère/récupère un GUID par session ASP.NET
SessionStorageService    → stocke des clé/valeur dans LiteDB indexés par GUID
UserSession              → service Scoped, wrappeur métier sur SessionStorageService
```

### `SessionParameter` (LiteDB)

```csharp
public class SessionParameter
{
    public int Id { get; set; }
    public string SessionId { get; set; }      // GUID ASP.NET session
    public string ParameterKey { get; set; }
    public string ParameterValue { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
```

Index LiteDB sur `SessionId` et `ParameterKey` pour des recherches performantes.

### `SessionGuard.razor`

Composant inclus dans `MainLayout`, surveille l'activité et redirige vers `/Account/Login` en cas d'expiration.

---

## Intégration Avanteam

### `AppQueryService`

Point d'entrée unique vers l'API Avanteam. Sélectionne la connexion à utiliser selon la société active de l'utilisateur (clé stockée en session).

**Méthodes principales** :

| Méthode | Description |
|---|---|
| `LoginAsync()` | Valide les credentials fournisseur |
| `FindUserByNameAsync()` / `FindUserByIdAsync()` | Résolution d'utilisateur pour Identity |
| `GetListDocsAsync()` | Liste de documents (factures) |
| `GetDocAsync()` | Détail d'un document |
| `SaveDocumentAsync()` | Sauvegarde un document (champs + fichiers) |
| `GetFileAsync()` | Téléchargement d'un fichier joint |
| `SendEmailAsync()` | Envoi d'email via Avanteam |
| `GetFormPresentation()` | Configuration JSON du formulaire |
| `GetListCodeFournisseursAsync()` | Codes fournisseurs disponibles |
| `GetListNumeroCommandeAsync()` | Bons de commande |
| `GetListContratAsync()` | Contrats |

### Format de connexion

```
Url=https://avanteam.../ExternPortalAccess.ashx;Token=<token>
```

Parsé par `ApsConnexionString` (propriétés `Url` et `Token`).

### Modèles de l'API (`ApsWeb/`)

| Classe | Rôle |
|---|---|
| `ApsDoc` | Document avec champs, fichiers, actions workflow |
| `ApsField` | Champ clé/valeur d'un document |
| `ApsFile` | Métadonnées d'un fichier joint |
| `ApsKeyValue` | Paire générique (listes, actions) |
| `ApsResponse` | Enveloppe de réponse |
| `ApsFileToField` | Mapping fichier uploadé → champ formulaire |

---

## Modèles de données

### `FactureModel`

Représente une facture du portail.

| Propriété | Type | Description |
|---|---|---|
| `IdDoc` | `string` | Identifiant Avanteam (clé primaire) |
| `IdForm` | `string` | Type de formulaire |
| `CanEdit` | `bool` | Permission de modification |
| `EditableFields` | `List<string>` | Champs modifiables |
| `NumeroCommande` | `string` | N° commande / contrat (requis) |
| `NumeroFacture` | `string` | Référence facture fournisseur (requis) |
| `DateFacture` | `DateTime?` | Date de la facture (requis) |
| `DateReception` | `DateTime?` | Date de réception (requis) |
| `MontantHT` | `double` | Montant hors taxes (requis) |
| `MontantTTC` | `double` | Montant toutes taxes (requis) |
| `Devise` | `string` | Devise, défaut `XPF` (requis) |
| `StatutExterne` | `string` | Statut dans Avanteam (lecture seule) |
| `FactureFile` | `IFormFile?` | Fichier à uploader |
| `UploadFiles` | `List<ApsFileToField>` | Fichiers uploadés mappés |
| `Files` | `List<ApsFile>` | Fichiers existants dans Avanteam |

### `FactureView` (enum)

```csharp
public enum FactureView
{
    Toutes,
    EnCours,
    EnLitige,
    EnAttente,
    TraiteeMoins6Mois,
    TraiteePlus6Mois
}
```

### `FormConfig` / `FieldConfig`

Métadonnées dynamiques d'un formulaire chargées depuis Avanteam.

```csharp
public class FormConfig
{
    public string IdForm { get; set; }
    public string Name { get; set; }
    public List<string> EditableFields { get; set; }
    public List<string> MandatoryFields { get; set; }
    public List<FieldConfig> Fields { get; set; }
}

public class FieldConfig
{
    public string Name { get; set; }
    public string TypeField { get; set; }   // text, date, file, select, ...
    public string Display { get; set; }     // Visible / ReadOnly / Hidden
    public string Accept { get; set; }      // .pdf, .jpg, .png, ...
    public bool Multiple { get; set; }
    public List<string> Options { get; set; }
}
```

### `PresentationConfig`

Configuration de mise en page des formulaires dynamiques.

```csharp
public class PresentationConfig
{
    public string Layout { get; set; }     // default | grid | columns | tabs
    public List<Section> Sections { get; set; }
}

public class Section
{
    public string Title { get; set; }
    public string Type { get; set; }       // default | grid | inline | card | group
    public int? Columns { get; set; }
    public List<string> Fields { get; set; }
    public string? CssClass { get; set; }
    public List<Section>? SubSections { get; set; }
}
```

---

## Services

### Enregistrement DI (`Program.cs`)

| Service | Lifetime | Interface |
|---|---|---|
| `AppQueryService` | Scoped | `IAppQueryService` |
| `FactureService` | Scoped | — |
| `FormConfigService` | Scoped | `IFormConfigService` |
| `UserSession` | Scoped | — |
| `SessionStorageService` | Singleton | `ISessionStorageService` |
| `SessionIdService` | Scoped | `ISessionIdService` |
| `ApsEmailSender` | Transient | `IEmailSender<ApplicationUser>` |

### `FactureService`

Couche métier pour les factures. Traduit entre `FactureModel` (vue applicative) et `ApsDoc` (format Avanteam).

```csharp
Task<List<ApsKeyValue>> GetCodeFournisseurs(string userName)
Task<string> GetDefaultDevise(string userName)
Task<List<FactureModel>> GetAllFactures(string userName, string view)
Task<FactureModel?> GetFacture(string userName, string idDoc)
Task<bool> SaveFacture(string userName, FactureModel facture,
    string? wkfAction = null, string? wkfComment = null)
Task<byte[]?> GetFile(string userName, string idFile)
Task<List<ApsKeyValue>> GetListNumeroCommande(string userName)
Task<List<ApsKeyValue>> GetListContrat(string userName)
Task<List<ApsKeyValue>> GetListSansReference(string userName)
```

### `ApsEmailSender`

Implémente `IEmailSender<ApplicationUser>`. Délègue à `AppQueryService.SendEmailAsync()`. Génère un HTML pour les emails de réinitialisation de mot de passe.

---

## Composants Blazor

### Pages principales

| Route | Composant | Description |
|---|---|---|
| `/` | `Home.razor` | Sélection de société + lien connexion |
| `/Factures` | `GridFactures.razor` | Liste des factures avec filtres |
| `/Factures/Create` | `CreateFacture.razor` | Formulaire de création |
| `/Factures/Edit/{id}` | `EditFacture.razor` | Modification d'une facture |
| `/Factures/View/{id}` | `ViewFacture.razor` | Consultation (lecture seule) |
| `/Account/Login` | `Login.razor` | Connexion Identity |
| `/Account/ForgotPassword` | `ForgotPassword.razor` | Réinitialisation mot de passe |

### `DataGrid.razor`

Grille générique réutilisable :
- Recherche globale full-text
- Filtres par colonne (texte, nombre, date, sélecteur)
- Tri multi-colonnes avec indicateurs visuels
- Colonnes configurables via `GridColumn.cs`
- Affichage du nombre de résultats

### `DynamicFormWithPresentation.razor`

Rendu de formulaires piloté par configuration :
- Lit `FormConfig` + `PresentationConfig` chargés depuis Avanteam
- Supporte les layouts : `default`, `grid`, `inline`, `card`, `group`
- Rendu des types de champs : `text`, `date`, `file`, `select`, `number`
- Upload de fichiers avec drag-and-drop
- Validation DataAnnotations

### `SessionGuard.razor`

Inclus dans `MainLayout`. Surveille la session et redirige vers la page de connexion en cas d'expiration (timeout 30 min).

### `LanguageSwitcher.razor`

Bascule FR/EN via l'endpoint `/api/culture/set`. Persiste le choix dans un cookie et redirige vers la page courante.

---

## Localisation

**Cultures supportées** : `fr` (défaut) et `en`.

**Fichiers de ressources** :

```
Resources/
├── SharedResource.resx       # FR — clés globales
├── SharedResource.en.resx    # EN — clés globales
├── Login.fr.resx             # FR — pages d'authentification
└── Login.en.resx             # EN — pages d'authentification
```

**Endpoint de changement de langue** (défini dans `Program.cs`) :

```
GET /api/culture/set?culture=en&redirectUri=/Factures
```

Écrit un cookie `Culture` et redirige. Le middleware ASP.NET Core lit ce cookie pour définir `CultureInfo.CurrentCulture`.

---

## Déploiement Docker

### `Dockerfile`

Build multi-stage :

```dockerfile
# Étape 1 — Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build-env
WORKDIR /app
COPY . .
RUN dotnet publish -c Release -o /publish

# Étape 2 — Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build-env /publish .
EXPOSE 8080
ENV ASPNETCORE_ENVIRONMENT=Production
VOLUME ["/root/.aspnet/DataProtection-Keys"]
ENTRYPOINT ["dotnet", "eHONO.dll"]
```

**Points d'attention** :
- L'image expose uniquement le port HTTP **8080**. Le HTTPS est délégué au reverse proxy (nginx, Traefik, etc.).
- Le volume `/root/.aspnet/DataProtection-Keys` doit être persistant pour ne pas invalider les cookies entre redémarrages.
- `session.db` doit également être dans un volume si la persistance de session entre redémarrages est requise.

---

## Flux applicatifs

### Connexion fournisseur

```
1. L'utilisateur sélectionne sa société sur Home.razor
2. La société est stockée en session (SessionStorageService)
3. Redirection vers /Account/Login
4. Login.razor soumet les credentials
5. CustomSignInManager appelle AppQueryService.LoginAsync()
6. Avanteam valide et retourne un token
7. Identity émet un cookie de session
8. Redirection vers /Factures
```

### Création de facture

```
1. Fournisseur accède à /Factures/Create
2. CreateFacture.razor charge les listes (commandes, contrats) via FactureService
3. Fournisseur remplit le formulaire et joint la facture PDF
4. Submit → FactureService.SaveFacture()
   ├── Convertit FactureModel → ApsDoc
   ├── Uploade les fichiers via AppQueryService
   └── Appelle AppQueryService.SaveDocumentAsync()
5. Redirection vers GridFactures avec confirmation
```

### Changement de langue

```
1. Clic sur LanguageSwitcher
2. Requête GET /api/culture/set?culture=en&redirectUri=<page-courante>
3. Cookie Culture écrit côté serveur
4. Redirection : le middleware lit le cookie et applique la culture
```

---

## Utilitaires (`Tools/`)

### `ApsString`

```csharp
static bool IsError(string txt)              // préfixe "ERROR:"
static string ExtractError(string txt)       // message après "ERROR:"
static DateTime? Convert2DateTime(string)    // format "dd/MM/yyyy"
static double? Convert2Double(string)        // culture fr-FR
```

---

## Points d'extension

- **Nouvelle société** : ajouter une entrée `AvanteamConnection_<Nom>` dans `appsettings.json` et l'exposer sur `Home.razor`.
- **Nouveau type de document** : créer un `FormConfig` côté Avanteam ; `DynamicFormWithPresentation` le rendra automatiquement.
- **Nouveau champ dans `FactureModel`** : mapper la propriété dans `FactureService` (méthodes `GetFacture` et `SaveFacture`).
- **Nouvelle langue** : ajouter les fichiers `.resx` correspondants et la culture dans `Program.cs`.
