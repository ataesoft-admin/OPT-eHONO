namespace ApsExternPortal.ApsWeb
{
    public class ApsTable
    {
        public string[]? ColumnNames { get; set; }
        public ApsRow[]? Rows { get; set; }
        public int CountDocs { get; set; }

        public ApsTable()
        {
        }

    }

    public class ApsRow
    {
        private List<ApsRowFile> _IdFiles = new List<ApsRowFile>();
        public string Id { get { return string.Format("{0}_{1}", KeyView, IdDoc); } set { } }
        public string IdDoc { get; set; } = string.Empty;
        public string[] Values { get; set; }= [];
        public int FilesCount { get; set; }
        public List<ApsRowFile> IdFiles
        {
            get { return _IdFiles; }
            set
            {
                _IdFiles.Clear();
                if (value != null)
                    _IdFiles.AddRange(value);
            }
        }
        /// <summary>
        /// Nom Application utilisé dans la vue des Favoris
        /// </summary>
        public string AppName { get; set; } = string.Empty;
        /// <summary>
        /// Clé utiliser pour reftrouver toutes les ligne d'une vue
        /// </summary>
        public string KeyView { get; set; } = string.Empty;

        public string StringValues
        {
            get { return string.Join(";", Values); }
        }

        public ApsRow()
        {
            FilesCount = 0;
        }

    }

    public class ApsRowFile
    {
        public string Id { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string DateUpdated { get; set; } = string.Empty;
        public string LocalPath { get; set; } = string.Empty;
        public DateTime DateDownloaded { get; set; } = DateTime.MinValue;

        public ApsRowFile()
        {
        }
    }
}
