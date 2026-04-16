namespace ApsExternPortal.ApsWeb
{
    public class ApsAction
    {
        public string Action { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Soft { get; set; } = "ApsExternPortal";
        public List<ApsKeyValue> KeyValues { get; private set; } = new List<ApsKeyValue>();
    }
}
