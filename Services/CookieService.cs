namespace eHONO.Services
{
    public class CookieService : ICookieService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CookieService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void SetCookie(string name, string value, int? expireDays = null)
        {
            var context = _httpContextAccessor.HttpContext;
            if (context == null) return;

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Path = "/"
            };

            if (expireDays.HasValue)
            {
                cookieOptions.Expires = DateTimeOffset.UtcNow.AddDays(expireDays.Value);
            }

            context.Response.Cookies.Append(name, value, cookieOptions);
        }

        public string? GetCookie(string name)
        {
            var context = _httpContextAccessor.HttpContext;
            if (context == null) return null;

            context.Request.Cookies.TryGetValue(name, out var value);
            return value;
        }

        public void DeleteCookie(string name)
        {
            var context = _httpContextAccessor.HttpContext;
            context?.Response.Cookies.Delete(name);
        }
    }
}
