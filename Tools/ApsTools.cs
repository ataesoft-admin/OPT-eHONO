using System.Text;

namespace eHONO.Tools
{
    public static class ApsTools
    {

        public static bool CheckFileTypeFileFromHeader(IFormFile file, string ext)
        {
            byte[] bytes;
            #region Read Header bytes
            using (var fs = new BinaryReader(file.OpenReadStream()))
            {
                bytes = new byte[20];
                fs.Read(bytes, 0, 20);
            }
            #endregion //Read Header bytes
            Encoding iso = Encoding.GetEncoding("ISO-8859-1");
            switch (ext.ToLower())
            {
                case ".pdf":
                    return CheckBytesHeader(bytes, "25 50 44 46 2D");
                case ".jpg":
                case ".jpeg":
                    return CheckBytesHeader(bytes, "FF D8 FF DB");  //https://en.wikipedia.org/wiki/List_of_file_signatures
                //case "doc xls ppt msg", "D0 CF 11 E0 A1 B1 1A E1"),
            }
            return true;
        }
        /// <summary>
        /// Convert a hexadecimal string to a byte array separate by space
        /// Exemple: 25 50 44 46 2D
        /// </summary>
        public static byte[] ConvertToBytes(string hexString)
        {
            string[] ar = hexString.Split(' ');
            byte[] retval = new byte[ar.Length];
            for (int i = 0; i < ar.Length; i++)
                retval[i] = Convert.ToByte(ar[i], 16);
            return retval;
        }
        public static bool CheckBytesHeader(byte[] fileHeader, string hexString)
        {
            byte[] validHeader = ConvertToBytes(hexString);
            for (int i = 0; i < validHeader.Length; i++)
            {
                if (i > fileHeader.Length)
                    return false;
                if (validHeader[i] != fileHeader[i])
                    return false;
            }
            return true;
        }
    }
}
