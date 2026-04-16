namespace eHONO.Services
{
    public interface ICookieService
    {
        void SetCookie(string name, string value, int? expireDays = null);
        string? GetCookie(string name);
        void DeleteCookie(string name);
    }
}
