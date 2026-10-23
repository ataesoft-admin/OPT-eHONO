namespace eHONO.Models
{
    public class FormConfig
    {
        public string IdForm { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public List<string> EditableFields { get; set; } = new();
        public List<string> MandatoryFields { get; set; } = new();
        public List<FieldConfig> Fields { get; set; } = new();
    }

    public class FieldConfig
    {
        public string Name { get; set; } = string.Empty;
        public string TypeField { get; set; } = string.Empty;
        public string Display { get; set; } = string.Empty;
        public string Accept { get; set; } = ".pdf,.jpg,.jpeg,.png"; // types autorisés (exemple)
        public bool Multiple { get; set; } = false;
        public List<string> Options { get; set; } = new();

        public bool IsEditable(FormConfig config) =>
            config.EditableFields.Contains(Name);

        public bool IsMandatory(FormConfig config) =>
            config.MandatoryFields.Contains(Name);

        public bool IsVisible => Display == "Visible" || Display == "ReadOnly";
        public bool IsReadOnly => Display == "ReadOnly";
    }

    
}
