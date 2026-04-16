namespace ApsExternPortal.ApsWeb
{
    public class ApsField
    {
        #region Properties
        public string Name { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        #endregion //Properties

        #region Constructor
        public ApsField() { }
        public ApsField(string name, string value) { Name = name; Value = value; }
        #endregion //Constructor
    }
    
}
