namespace eHONO.Models
{
    // Models/FormData.cs
    public class FormData
    {
        public Dictionary<string, object?> Values { get; set; } = new();

        public T? GetValue<T>(string fieldName)
        {
            if (Values.TryGetValue(fieldName, out var value) && value != null)
            {
                return (T)value;
            }
            return default;
        }

        public void SetValue(string fieldName, object? value)
        {
            Values[fieldName] = value;
        }
    }
}
