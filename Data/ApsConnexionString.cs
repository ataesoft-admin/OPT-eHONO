using System.Net.Http.Headers;

namespace eHONO.Data
{
    public class ApsConnectionString
    {
        public string Name { get; private set; } = "";
        public string UrlApp { get; private set; } = "";
        public string Token { get; private set; } = "";
        public ApsConnectionString(string name, string connectionString)
        {
            Name = name;
            if (!string.IsNullOrEmpty(connectionString))
            {
                string[] ar = connectionString.Split(';');
                if (ar != null)
                {
                    foreach (string s in ar)
                    {
                        string[] arOpt = s.Split("=");
                        if(arOpt!=null && arOpt.Length > 1)
                        {
                            if (arOpt[0]== "Url")
                                UrlApp = arOpt[1];
                            else if (arOpt[0] == "Token")
                                Token = arOpt[1];
                        }
                    }
                }
            }
        }
        //public QueryHttpService BuildQueryHttpService()
        //{
        //    return new QueryHttpService(Name, this);
        //}
    }
}
