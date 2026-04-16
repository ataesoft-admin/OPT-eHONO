using System.Globalization;

namespace eHONO.Tools
{
    public static class ApsString
    {

        #region public Methods
        public static bool IsError(string txt)
        {
            if (string.IsNullOrEmpty(txt) || txt.Length < "ERROR:".Length)
                return false;

            if (txt.Substring(0, "ERROR:".Length) == "ERROR:")
                return true;
            return false;
        }
        public static bool IsStartText(string txt, string checkValue)
        {
            if (string.IsNullOrEmpty(txt) && txt.Length < checkValue.Length)
                return false;

            if (txt.Substring(0, checkValue.Length) == checkValue)
                return true;
            return false;
        }
        public static string ExtractError(string txt)
        {
            if (string.IsNullOrEmpty(txt) && txt.Length < "ERROR:".Length)
                return string.Empty;

            if (txt.Substring(0, "ERROR:".Length) == "ERROR:")
                return txt.Substring(6);
            return string.Empty;
        }
        public static DateTime? Convert2DateTime(string value)
        {
            DateTime dt;
            if (DateTime.TryParseExact(value, "dd/MM/yyyy", new CultureInfo("fr-FR"), DateTimeStyles.None, out dt))
                return dt;
            return null;
        }
        public static double? Convert2Double(string value)
        {
            if (double.TryParse(value, NumberStyles.Number | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint, new CultureInfo("fr-FR"), out var dblRet))
            {
                return dblRet;
            }
            return null;
        }
        #endregion //public Methods
    }
}
