namespace ApsExternPortal.ApsWeb
{
    public class ApsFile
    {
        #region Properties
        public string IdFile { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public DateTime DateModification { get; set; }  
        public string FieldName { get; set; } = string.Empty;
        #endregion //Properties

        #region Constructor
        public ApsFile() { }
        public ApsFile(string idFile, string filename, DateTime date, long fileSize, string fieldName)
        {
            IdFile = idFile;
            FileName = filename;
            FileSize = fileSize;
            DateModification = date;
            FieldName = fieldName;
        }
        #endregion //Constructor

    }
}
