using eHONO.Tools;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Xml.Serialization;

namespace ApsExternPortal.ApsWeb
{
    public class ApsDoc
    {
        #region Private Fields
        private Dictionary<string, ApsField> dico = new Dictionary<string, ApsField>();
        private bool _CanWrite = false;
        #endregion //Private Fields

        #region Constructor
        public ApsDoc()
        {
        }
        #endregion //Constructor

        #region Properties
        public string IdDoc { get; set; } = string.Empty;
        public string IdForm { get; set; } = string.Empty;
        public string Reference { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;

        public bool CanWrite { get { return _CanWrite; } set { _CanWrite = value; } }
        public string[]? EditableFields { get; set; }
        public string[]? MandatoryFields { get; set; }
        public ApsKeyValue[]? WkfActions { get; set; }
        public ApsKeyValue[]? Actions { get; set; }
        public ApsFile[]? Files { get; set; }
        public ApsField[]? Fields
        {
            get
            {
                return dico.Values.ToArray();
            }
            set
            {

                if (value == null)
                    dico.Clear();
                else
                {
                    foreach (ApsField fld in value)
                    {
                        dico[fld.Name] = fld;
                    }
                }
            }
        }
        [XmlIgnore]
        public int Count
        {
            get { return dico.Count; }
        }
        [XmlIgnore]
        public ApsField? this[string key]
        {
            get
            {
                if (key == null) return null;
                if (this.dico.ContainsKey(key))
                    return this.dico[key];
                return null;
            }
            set
            {
                if (value != null)
                    this.dico[key] = value;
            }
        }
        #endregion //Properties

        public string GetStringValue(string nameField)
        {
            if (this.dico.ContainsKey(nameField))
            {
                return this.dico[nameField].Value;
            }
            return string.Empty;
        }
        public DateTime? GetDateValue(string nameField)
        {
            if (this.dico.ContainsKey(nameField))
            {
                string sValue= this.dico[nameField].Value;
                return ApsString.Convert2DateTime(sValue);
            }
            return null;
        }
        public double? GetDoubleValue(string nameField)
        {
            if (this.dico.ContainsKey(nameField))
            {
                string sValue = this.dico[nameField].Value;
                return ApsString.Convert2Double(sValue);
            }
            return null;
        }
    }
}
