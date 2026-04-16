namespace eHONO.Models
{
    public class SessionParameter
    {
        public int Id { get; set; }
        public string SessionId { get; set; } = string.Empty;
        public string ParameterKey { get; set; } = string.Empty;
        public string ParameterValue { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
