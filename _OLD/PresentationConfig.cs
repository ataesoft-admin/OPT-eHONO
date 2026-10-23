namespace eHONO.Models
{
    // Models/PresentationConfig.cs

    public class PresentationConfig
    {
        public string Layout { get; set; } = "default"; // default, grid, columns, tabs
        public List<Section> Sections { get; set; } = new();
    }

    public class Section
    {
        public string Title { get; set; } = string.Empty;
        public string Type { get; set; } = "default"; // default, grid, inline, card, group
        public int? Columns { get; set; } // Pour les grilles
        public List<string> Fields { get; set; } = new(); // Noms des champs à afficher
        public string? CssClass { get; set; } // Classes CSS personnalisées
        public List<Section>? SubSections { get; set; } // Sections imbriquées
    }

    // Extension pour la configuration complète
    public class FormConfigWithPresentation : FormConfig
    {
        public PresentationConfig? Presentation { get; set; }
    }

    // Exemple d'utilisation dans le JSON:
    /*
    {
      "IdForm": "Facture",
      "Name": "Facture",
      "EditableFields": ["ReferenceExterne","DateReception","Fournisseur"],
      "MandatoryFields": ["ReferenceExterne","Fournisseur"],
      "Presentation": {
        "Layout": "default",
        "Sections": [
          {
            "Title": "Informations principales",
            "Type": "grid",
            "Columns": 2,
            "Fields": ["ReferenceExterne", "DateReception", "Fournisseur", "CodeFournisseur"]
          },
          {
            "Title": "Détails financiers",
            "Type": "inline",
            "Fields": ["Devise", "MontantHTDevise", "MontantTTCDevise"]
          },
          {
            "Title": "Documents",
            "Type": "card",
            "Fields": ["FactureFichier"]
          }
        ]
      },
      "Fields": [...]
    }
    */
}
