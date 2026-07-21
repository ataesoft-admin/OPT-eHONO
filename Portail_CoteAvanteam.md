# Documentation technique coté Avanteam — eHONO

Portail fournisseurs pour la gestion des factures, intégré à la plateforme Avanteam.
---

## Table des matières

1. [Composants dans Avanteam](#composants-dans-avanteam)
2. [Configuration Formulaire Facture](#configuration-formulaire-facture)
3. [Configuration données exposées sur la facture](#configuration-donnees-exposees-sur-la-facture)
4. [Configuration listes des factures](#configuration-listes-des-factures)
5. [Configuration Token API Portail](#configuration-token-api-portail)
6. [Configuration autorisation du Handler](#configuration-autorisation-du-handler)
7. [Configuration de la liste des services](#configuration-de-la-liste-des-services)
8. [Droits de modifications pour le fournisseur](#droits-de-modifications-pour-le-fournisseur)

---

## Composants dans Avanteam

Bin/AtaeSoft.Modules.PortalExternAccess.dll
Modules/ExternAccess/ExternPortalAccess.ashx
Modules/ExternAccess/JSonEditor.aspx
Modules/ExternAccess/JSonEditor.aspx.cs

---

## Configuration Formulaire Facture

Dans le formulaire "Facture" ajouter un champ "PortailExt_Msg" :
	- Type : Texte
	- Libellé : Message (Portail Externe)
	- Option : SQLSize=4000
	
Dans le formulaire "Facture" ajouter un champ "PortailExt_SansCAC"
	- Type : Texte
	- Multivalué
	- Contient une resource de l'annuaire

Dans le formulaire "Facture" ajouter un champ "EtatFacture" :
	- Type : Texte
	- Libellé : Etat de la facture
	- Option : SQLSize=255
	- Option : Keywords
		SQL=SELECT LV.text+'|'+LV.value FROM ListNames LN
		INNER JOIN ListValues LV ON LV.id_list=LN.id
		WHERE LN.name in (
			SELECT 'Etat Facture-BAP' FROM DocumentProcess DP  WHERE id_document=@id AND current_activity='Facture.BAP'
			UNION ALL 
			SELECT 'Etat Facture' FROM DocumentProcess DP  WHERE id_document=@id AND current_activity!='Facture.BAP'
		)
	
---

## Configuration données exposées sur la facture

Les données exposées par les requêtes des vues ou d'affichage du formlaire sont filtrées.
Ce filtre se paramétre sur la page "/IM/Modules/ExternAccess/JSonEditor.aspx"
	- Selectionner dans "Type":  "Description Modèle Document"
	- Selectionner ensuite dans le champ suivant "Facture"
	- Cliquer sur le bouton "Ouvrir"
	- Ajouter/Supprimer des champs dans la section "Fields" suivant votre besoin
		| Champ | Type |
		|---|---|
		|ReferenceCACX3|Texte|
		|ReferenceExterne|Texte|
		|DateReception|Date|
		|creation_date|Date|
		|created_by|Texte|
		|Fournisseur|Texte|
		|StatutExterne|Texte|
		|CodeFournisseur|Texte|
		|FactureFichier|File|
		|Devise|Texte|
		|MontantHTDevise|Nombre|
		|MontantTTCDevise|Nombre|
		|DateFacture|Date|
		|PortailExt_Msg|Texte|
	- Cliquer sur le bouton "Enregister" pour valider vos modifications
		
---

## Configuration listes des factures

Le paramétrage des listes de factures se fait sur la page "/IM/Modules/ExternAccess/JSonEditor.aspx"
	- Selectionner dans "Type": "Requête liste documents"
	- Selectionner ensuite dans le champ suivant "Factures" ou "Factures (EnCours)","Factures (EnLitige)","Factures traités (Moins de 6 mois)","Factures traités (Plus de 6 mois)"
	- Cliquer sur le bouton "Ouvrir"
	- Modifier la requête SQL dans la section "SqlQuery"
		vous pouvez utiliser {TOP} pour limité les éléments. Ce paramétre sera envoyé par le portail.
	- Dans la section "Options" vous devez avoir :
		| Name | Value |
		|---|---|
		|CustomSqlParam|CodeFournisseur|
		
---

## Configuration Token API Portail

Dans le fichier ".../PStudio.Configuration/programs.ini" :
	- rechercher la section "[PStudio.Net.Web\IM\;...]"
	- a la fin de cette section ajouter les lignes suivantes
		ExternAccess.Key=Avanteam-Token-Key------------------
		#ExternAccess.Portal.SaveJson 0:pas de log 1:avec log (DEV)
		ExternAccess.Portal.SaveJson=0
	- Enregister le fichier
	- Faire un recyclage du pool IIS de l'application Invoice Manager
	
---

## Configuration autorisation du Handler

Dans le web.config rajouter les lignes suivantes (à la suite des autres <Location ..>)

	<location path="Modules/ExternAccess/ExternPortalAccess.ashx">
		<system.web>
			<authorization>
				<allow users="?" />
			</authorization>
		</system.web>
	</location>

---

## Configuration de la liste des services
Pour les facture sans référence, le fourniseur peux choisir dans une liste de service.
Cette liste de serice est configurable dans la liste de valeur "IM_Portail_SansReference"
	|Texte|Valeur|Abréviation|
	|---|---|---|
	|Libellé du service (CN)|Nom du service (DN)|Liste des emails séparés par ;|
	
---

## Droits de modifications pour le fournisseur	

Le fournisseur peux modifier une facture si :
	- il est interfenant de l'étape du workflow
	- le champ "EtatFacture" est égale : "A refaire" ou "Suspendue"
	
Lorsque le champ "EtatFacture" à la valeur "A refaire" les champs suivant sont modifiable :
	- DateFacture
	- Devise
	- MontantHT
	- MontantTTC
	- FactureFichier
	
PS: Ces paramétres sont codés dans le fichiers ".../Modules/ExternAccess/ExternPortalAccess.ashx"
	- CanWriteDocumentExt
	- GetEditableFields
	
---

## Modification du workflow

	- Ajouter des actions
	- Ajouter une action de validation "PortailValider" masquer pour tout les utilisateurs
	
	- Email retour portail
	- Vider les champs EtatFacture, PortailExt_Msg lors de l'action "PortailValider"