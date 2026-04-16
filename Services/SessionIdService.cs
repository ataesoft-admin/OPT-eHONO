namespace eHONO.Services
{
    public interface ISessionIdService
    {
        string GetOrCreateSessionId();
    }

    public class SessionIdService : ISessionIdService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string SessionIdKey = "__AppSessionId";

        public SessionIdService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetOrCreateSessionId()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null)
            {
                throw new InvalidOperationException("HttpContext n'est pas disponible");
            }

            // Essayer de récupérer l'ID de session depuis la session ASP.NET Core
            var sessionId = httpContext.Session.GetString(SessionIdKey);

            if (string.IsNullOrEmpty(sessionId))
            {
                // Créer un nouvel ID de session unique
                sessionId = Guid.NewGuid().ToString("N"); // Format sans tirets
                httpContext.Session.SetString(SessionIdKey, sessionId);
            }

            return sessionId;
        }
    }
}
