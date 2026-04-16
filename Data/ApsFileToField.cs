using Microsoft.AspNetCore.Components.Forms;

namespace eHONO.Data
{
    public class ApsFileToField
    {
        public string KeyFileName { get; set; } = string.Empty;
        public string FieldName { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public byte[] FileContent { get; set; } = Array.Empty<byte>();

    }
}
