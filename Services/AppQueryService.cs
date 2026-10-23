using ApsExternPortal.ApsWeb;
using eHONO.Data;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Localization;
using System.Net.Http.Headers;
using System.Text.Json;

namespace eHONO.Services
{
    public class AppQueryService : IAppQueryService
    {
        #region Private Fields
        private readonly ISessionIdService _SessionIdService;
        private readonly ISessionStorageService _SessionStorage;
        private readonly IDistributedCache _Cache;
        private readonly IHttpClientFactory _HttpClientFactory;
        private readonly ILogger<AppQueryService> _Logger;
        private readonly IStringLocalizer<SharedResource> _L;
        private string? _CurrentAppName;
        private string? _CodeFour;
        private bool isInitialized = false;

        //private QueryHttpService? _HttpService;
        #region private Fields
        private HttpClient? _QueryClient;
        private ApsConnectionString? _CnxInfo;
        private string _Name = string.Empty;
        #endregion //private Fields

        private Dictionary<string, string> _DicoUrls=new Dictionary<string, string>();
        #endregion //Private Fields

        #region Properties
        /// <summary>
        /// Client Http pour exécuter les requêtes
        /// </summary>
        protected HttpClient? QueryClient
        {
            get { return _QueryClient; }
        }
        public string? CurrentAppName { get { return _CurrentAppName; } }
        public string CodeFour { get { return _CodeFour ?? ""; } } 
        #endregion Properties


        public AppQueryService(IConfiguration configuration, ISessionIdService SessionIdService, ISessionStorageService SessionStorage, IDistributedCache cache, IHttpClientFactory httpClientFactory, ILogger<AppQueryService> logger, IStringLocalizer<SharedResource> localizer)
        {
            _SessionIdService = SessionIdService;
            _SessionStorage = SessionStorage;
            _Cache = cache;
            _HttpClientFactory = httpClientFactory;
            _Logger = logger;
            _L = localizer;
            InitializeMe();
            AddConnexion(configuration, "OPT");
            AddConnexion(configuration, "FareRata");
            AddConnexion(configuration, "ONATi");
            AddConnexion(configuration, "OPTLocal");
            //Console.WriteLine($"[AppQueryService] créé ");//: {SessionId}");
        }
        public void InitializeMe()
        {
            if (isInitialized)
                return;
            string sessionID = _SessionIdService.GetOrCreateSessionId();
            string appName = _SessionStorage.GetParameter(sessionID, "CurrentAppName") ?? "";
            _CodeFour = _SessionStorage.GetParameter(sessionID, "CodeFour");

            isInitialized = SetupQueryClient(appName);
        }
        private void AddConnexion(IConfiguration configuration, string nameConnexion)
        {
            string? cnx = configuration.GetConnectionString("AvanteamConnection_" + nameConnexion);
            if (!string.IsNullOrEmpty(cnx))
                _DicoUrls.Add(nameConnexion, cnx);
        }
        private bool SetupQueryClient(string appName)
        {
            _QueryClient = null;
            _CurrentAppName = null;
            if (_DicoUrls.ContainsKey(appName))
            {
                _CurrentAppName = appName;
                ApsConnectionString cnx = new ApsConnectionString(_CurrentAppName, _DicoUrls[_CurrentAppName]);
                _Name = _CurrentAppName;
                _CnxInfo = cnx;
                _QueryClient = _HttpClientFactory.CreateClient();
                _QueryClient.BaseAddress = new Uri(cnx.UrlApp);
                _QueryClient.DefaultRequestHeaders.Accept.Clear();
                _QueryClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                #region UserAgent
                _QueryClient.DefaultRequestHeaders.UserAgent.TryParseAdd(string.Format("Avanteam Extern Portal/{0} ({1})", "1.0.0", "AspNetCore"));
                #endregion UserAgent

                #region Set Token
                _QueryClient.DefaultRequestHeaders.Remove("ApsAccessToken");
                _QueryClient.DefaultRequestHeaders.Add("ApsAccessToken", cnx.Token);
                #endregion //Set Token
                return true;
            }
            return false;
        }
        #region IAppQueryService
        public bool SetCurrentApp(string appName)
        {
            if (isInitialized && _CurrentAppName == appName)
            {
                return true;
            }
            if( SetupQueryClient(appName))
            {
                string sessionID = _SessionIdService.GetOrCreateSessionId();
                _SessionStorage.SetParameter(sessionID, "CurrentAppName", _CurrentAppName!);
                return true;
            }
            
            return false;
        }


        #endregion //IAppQueryService

        //public string Name => _HttpService != null ? _HttpService.Name : string.Empty;

        #region Security and Login
        /// <summary>
        /// Find role by id
        /// </summary>
        /// <returns>Nom du role</returns>
        public async Task<string> FindRoleByIdAsync(string id)
        {
            try
            {
                if (QueryClient == null)
                    return string.Empty;

                ApsAction apsAct = new ApsAction { Action = "GetRoleById" };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "IdRole", Value = id });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return string.Empty;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                        return apsResp.ReturnValue;
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.FindRoleByIdAsync a échoué (id={Id})", id);
                return string.Empty;
            }
        }

        /// <summary>
        /// Find role by name
        /// </summary>
        /// <returns>Nom du role</returns>
        public async Task<string> FindRoleByNameAsync(string name)
        {
            try
            {
                if (QueryClient == null)
                    return string.Empty;

                ApsAction apsAct = new ApsAction { Action = "GetRoleByName" };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "NameRole", Value = name });

                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return string.Empty;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                        return apsResp.ReturnValue;
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.FindRoleByNameAsync a échoué (name={Name})", name);
                return string.Empty;
            }
        }
        /// <summary>
        /// Find role by name
        /// </summary>
        /// <returns>Nom du role</returns>
        public async Task<ApplicationUser?> FindUserByEmailAsync(string email, CancellationToken cancellationToken)
        {
            try
            {
                if (QueryClient == null)
                    return null;
                ApsAction apsAct = new ApsAction { Action = "GetUserByEmail" };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "Email", Value = email });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return null;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        return JsonSerializer.Deserialize<ApplicationUser>(apsResp.ReturnValue);
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.FindUserByEmailAsync a échoué (email={Email})", email);
                return null;
            }
        }
        /// <summary>
        /// Find role by name
        /// </summary>
        /// <returns>Nom du role</returns>
        public async Task<ApplicationUser?> FindUserByIdAsync(string userId, CancellationToken cancellationToken)
        {
            try
            {
                if (QueryClient == null)
                    return null;
                ApsAction apsAct = new ApsAction { Action = "GetUserById" };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "IdUser", Value = userId });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return null;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                        return JsonSerializer.Deserialize<ApplicationUser>(apsResp.ReturnValue);
                }
                return null;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.FindUserByIdAsync a échoué (userId={UserId})", userId);
                return null;
            }
        }
        /// <summary>
        /// Find role by name
        /// </summary>
        /// <returns>Nom du role</returns>
        public async Task<ApplicationUser?> FindUserByNameAsync(string userName, CancellationToken cancellationToken)
        {
            try
            {
                if (QueryClient == null)
                    return null;
                ApsAction apsAct = new ApsAction { Action = "GetUserByName" };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "UserName", Value = userName });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return null;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        ApplicationUser? u = JsonSerializer.Deserialize<ApplicationUser>(apsResp.ReturnValue);
                        return u;
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.FindUserByNameAsync a échoué (userName={UserName})", userName);
                return null;
            }
        }

        /// <summary>
        /// Get user rôles
        /// </summary>
        /// <returns>Liste des rôles de l'utilisateur </returns>
        public async Task<IList<string>> GetUserRolesAsync(string nameUser, CancellationToken cancellationToken)
        {
            List<string> list = new List<string>();
            try
            {
                if (QueryClient == null)
                    return list;
                ApsAction apsAct = new ApsAction { Action = "GetUserRoles" };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "UserName", Value = nameUser });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return list;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        return JsonSerializer.Deserialize<List<string>>(apsResp.ReturnValue) ?? list;
                    }
                }
                return list;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.GetUserRolesAsync a échoué (nameUser={NameUser})", nameUser);
                return list;
            }
        }
        /// <summary>
        /// Get user rôles
        /// </summary>
        /// <returns>Liste des rôles de l'utilisateur </returns>
        public async Task<IList<ApplicationUser>> GetUsersInRolesAsync(string roleName, CancellationToken cancellationToken)
        {
            List<ApplicationUser> list = new List<ApplicationUser>();
            try
            {
                if (QueryClient == null)
                    return list;
                ApsAction apsAct = new ApsAction { Action = "GetUsersInRoles" };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "RoleName", Value = roleName });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return list;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        return JsonSerializer.Deserialize<List<ApplicationUser>>(apsResp.ReturnValue) ?? list;
                    }
                }
                return list;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.GetUsersInRolesAsync a échoué (roleName={RoleName})", roleName);
                return list;
            }
        }
        /// <summary>
        /// Login user
        /// </summary>
        /// <returns></returns>
        public async Task<string> LoginAsync(string userName, string password)
        {
            try
            {
                if (QueryClient == null)
                    return string.Empty;
                ApsAction apsAct = new ApsAction { Action = "Login" };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "UserName", Value = userName });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "Password", Value = password });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return string.Empty;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        return apsResp.ReturnValue;
                    }
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.LoginAsync a échoué (userName={UserName})", userName);
                return string.Empty;
            }
        }
        /// <summary>
        /// Change user password
        /// </summary>
        /// <returns></returns>
        public async Task<string> ChangePasswordAsync(string userName, string password, string hashPassword)
        {
            try
            {
                if (QueryClient == null)
                    return string.Empty;
                ApsAction apsAct = new ApsAction { Action = "ChangePassword" };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "UserName", Value = userName });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "Password", Value = password });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "HashPassword", Value = hashPassword });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);

                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return string.Empty;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        return apsResp.ReturnValue;
                    }
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.ChangePasswordAsync a échoué (userName={UserName})", userName);
                return string.Empty;
            }
        }
        /// <summary>
        /// Update user info
        /// </summary>
        /// <returns></returns>
        public async Task<string?> UpdateUserInfoAsync(ApplicationUser apsUser)
        {
            try
            {
                if (QueryClient == null)
                    return string.Empty;
                ApsAction apsAct = new ApsAction { Action = "UpdateUserInfo" };
                apsAct.Author = apsUser.Email ?? "";
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "PhoneNumber", Value = apsUser.PhoneNumber ?? "" });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "HashPassword", Value = apsUser.PasswordHash ?? "" });

                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return string.Empty;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        return apsResp.ReturnValue;
                    }
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.UpdateUserInfoAsync a échoué (email={Email})", apsUser.Email);
                return string.Empty;
            }
        }
        #endregion Security and Login

        /// <summary>
        /// Send Email
        /// </summary>
        /// <returns>success or failure</returns>
        public async Task<bool> SendEmailAsync(string email, string subject, string htmlMessage)
        {
            try
            {
                if (QueryClient == null)
                    return false;
                ApsAction apsAct = new ApsAction { Action = "SendEmail" };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "Email", Value = email });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "Subject", Value = subject });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "Message", Value = htmlMessage });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return false;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        return apsResp.ReturnValue == "Success";
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.SendEmailAsync a échoué (email={Email})", email);
                return false;
            }
        }
        public async Task<ApsEmailTemplate?> GetEmailTemplateAsync(string nameTemplate, string language)
        {
            try
            {
                if (QueryClient == null)
                    return null;
                ApsAction apsAct = new ApsAction { Action = "GetEmailTemplate" };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "NameTemplate", Value = nameTemplate });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "Language", Value = language });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return null;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        return JsonSerializer.Deserialize<ApsEmailTemplate>(apsResp.ReturnValue);
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.GetEmailTemplateAsync a échoué (nameTemplate={NameTemplate})", nameTemplate);
                return null;
            }
        }
        /// <summary>
        ///
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="nameQuery"></param>
        /// <param name="start"></param>
        /// <param name="max"></param>
        /// <param name="filter"></param>
        /// <returns></returns>
        public async Task<ApsTable?> RunQueryAsync(string userName, string nameQuery, int start, int max, string filter)
        {
            try
            {
                if (QueryClient == null)
                    return null;

                ApsAction apsAct = new ApsAction
                {
                    Action = "RunQuery",
                    Author = userName
                };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "[CodeFour]", Value = CodeFour }); //JR 2025-10-03
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "NameQuery", Value = nameQuery });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "Max", Value = max.ToString() });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "Start", Value = start.ToString() });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "Filter", Value = filter });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return null;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        return JsonSerializer.Deserialize<ApsTable>(apsResp.ReturnValue);
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.RunQueryAsync a échoué (nameQuery={NameQuery})", nameQuery);
                return null;
            }
        }

        public async Task<bool> RelancePortailAsync(string userName, string idDoc, string nameModelEmail)
        {
            try
            {
                if (QueryClient == null)
                    return false;
                ApsAction apsAct = new ApsAction { Action = "RelancePortail" };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "IdDoc", Value = idDoc });
                if (string.IsNullOrEmpty(nameModelEmail) == false)
                    apsAct.KeyValues.Add(new ApsKeyValue { Name = "NameTemplate", Value = nameModelEmail });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return false;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        return apsResp.ReturnValue == "Success";
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.RelancePortailAsync a échoué (idDoc={idDoc})", idDoc);
                return false;
            }
        }

        #region Cache
        private static readonly string[] _FactureViews = { "FacturesEnCours", "FacturesEnLitige", "Factures", "FacturesTraiteesMoins6", "FacturesTraiteesPlus6" };

        private async Task<T> GetCachedAsync<T>(string key, TimeSpan ttl, Func<Task<T>> fetch)
        {
            try
            {
                string? cached = await _Cache.GetStringAsync(key).ConfigureAwait(false);
                if (!string.IsNullOrEmpty(cached))
                {
                    T? value = JsonSerializer.Deserialize<T>(cached);
                    if (value != null)
                        return value;
                }
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.GetCachedAsync: lecture du cache en échec (key={Key})", key);
            }

            T result = await fetch().ConfigureAwait(false);
            try
            {
                await _Cache.SetStringAsync(
                    key,
                    JsonSerializer.Serialize(result),
                    new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = ttl }
                ).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.GetCachedAsync: écriture du cache en échec (key={Key})", key);
            }
            return result;
        }

        private async Task InvalidateFacturesCache(string userName)
        {
            foreach (string view in _FactureViews)
            {
                try
                {
                    await _Cache.RemoveAsync($"aps:{_CurrentAppName}:factures:{userName}:{view}").ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    // Non bloquant : au pire la donnée restera en cache jusqu'à expiration (90s).
                    _Logger.LogWarning(ex, "AppQueryService.InvalidateFacturesCache: échec pour la vue {View} (userName={UserName})", view, userName);
                }
            }
        }
        #endregion //Cache

        #region Facture
        /// <summary>
        /// Get List Docs
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="nameList"></param>
        /// <returns></returns>
        public async Task<List<ApsDoc>> GetListDocsAsync(string userName, string nameList)
        {
            return await GetCachedAsync(
                $"aps:{_CurrentAppName}:factures:{userName}:{nameList}",
                TimeSpan.FromSeconds(90),
                () => FetchListDocsAsync(userName, nameList)).ConfigureAwait(false);
        }
        private async Task<List<ApsDoc>> FetchListDocsAsync(string userName, string nameList)
        {
            List<ApsDoc> list = new List<ApsDoc>();
            try
            {
                if (QueryClient == null)
                    return list;

                ApsAction apsAct = new ApsAction { Action = "GetListDocs" };
                apsAct.Author = userName;
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "[CodeFour]", Value = CodeFour }); //JR 2025-10-03
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "NameListDocs", Value = nameList });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return list;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        var lst = JsonSerializer.Deserialize<List<ApsDoc>>(apsResp.ReturnValue);
                        if (lst != null)
                            return lst;
                    }
                }
                return list;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.FetchListDocsAsync a échoué (userName={UserName}, nameList={NameList})", userName, nameList);
                return list;
            }
        }
        /// <summary>
        ///
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<List<ApsKeyValue>> GetListNumeroCommandeAsync(string userName)
        {
            return await GetCachedAsync(
                $"aps:{_CurrentAppName}:numcommande:{userName}",
                TimeSpan.FromMinutes(10),
                () => FetchListNumeroCommandeAsync(userName)).ConfigureAwait(false);
        }
        private async Task<List<ApsKeyValue>> FetchListNumeroCommandeAsync(string userName)
        {
            List<ApsKeyValue> list = new List<ApsKeyValue>();
            try
            {
                if (QueryClient == null)
                    return list;

                ApsAction apsAct = new ApsAction
                {
                    Action = "GetListCommande",
                    Author = userName
                };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "[CodeFour]", Value = CodeFour }); //JR 2025-10-03
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return list;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        var lst = JsonSerializer.Deserialize<List<ApsKeyValue>>(apsResp.ReturnValue);
                        if (lst != null) return lst;
                    }
                }
                return list;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.FetchListNumeroCommandeAsync a échoué (userName={UserName})", userName);
                return list;
            }
        }
        /// <summary>
        ///
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<List<ApsKeyValue>> GetListContratAsync(string userName)
        {
            return await GetCachedAsync(
                $"aps:{_CurrentAppName}:contrat:{userName}",
                TimeSpan.FromMinutes(10),
                () => FetchListContratAsync(userName)).ConfigureAwait(false);
        }
        private async Task<List<ApsKeyValue>> FetchListContratAsync(string userName)
        {
            List<ApsKeyValue> list = new List<ApsKeyValue>();
            try
            {
                if (QueryClient == null)
                    return list;

                ApsAction apsAct = new ApsAction
                {
                    Action = "GetListContrat",
                    Author = userName
                };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "[CodeFour]", Value = CodeFour }); //JR 2025-10-03
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return list;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        var lst = JsonSerializer.Deserialize<List<ApsKeyValue>>(apsResp.ReturnValue);
                        if (lst != null) return lst;
                    }
                }
                return list;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.FetchListContratAsync a échoué (userName={UserName})", userName);
                return list;
            }
        }
        /// <summary>
        ///
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<List<ApsKeyValue>> GetListSansReferenceAsync(string userName)
        {
            return await GetCachedAsync(
                $"aps:{_CurrentAppName}:sansref:{userName}",
                TimeSpan.FromMinutes(10),
                () => FetchListSansReferenceAsync(userName)).ConfigureAwait(false);
        }
        private async Task<List<ApsKeyValue>> FetchListSansReferenceAsync(string userName)
        {
            List<ApsKeyValue> list = new List<ApsKeyValue>();
            try
            {
                if (QueryClient == null)
                    return list;

                ApsAction apsAct = new ApsAction
                {
                    Action = "GetListSansReference",
                    Author = userName
                };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "[CodeFour]", Value = CodeFour }); //JR 2025-10-03
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return list;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        var lst = JsonSerializer.Deserialize<List<ApsKeyValue>>(apsResp.ReturnValue);
                        if (lst != null) return lst;
                    }
                }
                return list;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.FetchListSansReferenceAsync a échoué (userName={UserName})", userName);
                return list;
            }
        }
        public async Task<List<ApsKeyValue>> GetListCodeFournisseursAsync(string userName)
        {
            return await GetCachedAsync(
                $"aps:{_CurrentAppName}:fournisseurs:{userName}",
                TimeSpan.FromMinutes(10),
                () => FetchListCodeFournisseursAsync(userName)).ConfigureAwait(false);
        }
        private async Task<List<ApsKeyValue>> FetchListCodeFournisseursAsync(string userName)
        {
            List<ApsKeyValue> list = new List<ApsKeyValue>();
            try
            {
                if (QueryClient == null)
                    return list;

                ApsAction apsAct = new ApsAction
                {
                    Action = "GetListCodeFournisseurs",
                    Author = userName
                };
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return list;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        var lst = JsonSerializer.Deserialize<List<ApsKeyValue>>(apsResp.ReturnValue);
                        if (lst != null) return lst;
                    }
                }
                return list;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.FetchListCodeFournisseursAsync a échoué (userName={UserName})", userName);
                return list;
            }
        }
        /// <summary>
        ///
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<List<string>> GetListDeviseAsync(string userName)
        {
            List<string> list = new List<string>();
            try
            {
                if (QueryClient == null)
                    return list;

                ApsAction apsAct = new ApsAction
                {
                    Action = "GetListDevise",
                    Author = userName
                };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "[CodeFour]", Value = CodeFour }); //JR 2025-10-03
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return list;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        var lst = JsonSerializer.Deserialize<List<string>>(apsResp.ReturnValue);
                        if (lst != null) return lst;
                    }
                }
                return list;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.GetListDeviseAsync a échoué (userName={UserName})", userName);
                return list;
            }
        }
        /// <summary>
        ///
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<string> GetDefaultDeviseAsync(string userName)
        {
            return await GetCachedAsync(
                $"aps:{_CurrentAppName}:devise:{userName}",
                TimeSpan.FromMinutes(10),
                () => FetchDefaultDeviseAsync(userName)).ConfigureAwait(false);
        }
        private async Task<string> FetchDefaultDeviseAsync(string userName)
        {
            try
            {
                if (QueryClient == null)
                    return string.Empty;

                ApsAction apsAct = new ApsAction
                {
                    Action = "GetDefaultDevise",
                    Author = userName
                };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "[CodeFour]", Value = CodeFour }); //JR 2025-10-03
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return string.Empty;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        if (!string.IsNullOrEmpty(apsResp.ReturnValue)) 
                            return apsResp.ReturnValue;
                    }
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.FetchDefaultDeviseAsync a échoué (userName={UserName})", userName);
                return string.Empty;
            }
        }
        /// <summary>
        ///
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="valeurs"></param>
        /// <param name="files"></param>
        /// <returns>Message d'erreur, ou chaîne vide si l'enregistrement a réussi</returns>
        public async Task<string> SaveDocumentAsync(string userName, List<ApsKeyValue> valeurs, List<ApsFileToField> files)
        {
            try
            {
                if (QueryClient == null)
                    return _L["SaveErrorServiceUnavailable"];

                ApsAction apsAct = new ApsAction
                {
                    Action = "SaveDoc",
                    Author = userName,
                };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "[CodeFour]", Value = CodeFour }); //JR 2025-10-03
                apsAct.KeyValues.AddRange(valeurs);

                HttpResponseMessage response;
                if (files != null && files.Count > 0)
                {
                    foreach (ApsFileToField f in files)
                    {
                        //TODO clean filename
                        apsAct.KeyValues.Add(new ApsKeyValue { Name = "FILE_" + f.KeyFileName, Value = string.Format("{0}|{1}", f.FieldName, f.FileName) });
                    }
                    using (var formData = new MultipartFormDataContent())
                    {
                        formData.Add(new StringContent(JsonSerializer.Serialize(apsAct)), "json");
                        foreach (ApsFileToField f in files)
                        {
                            //formData.Add(new StreamContent(f.FileValue.OpenReadStream()), f.KeyFileName, f.KeyFileName);
                            formData.Add(new ByteArrayContent(f.FileContent), f.KeyFileName, f.KeyFileName);
                        }
                        response = await QueryClient.PostAsync("?Run", formData).ConfigureAwait(false);
                    }
                }
                else
                {
                    response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                }
                if (!response.IsSuccessStatusCode)
                    return _L["SaveErrorHttp", (int)response.StatusCode, response.ReasonPhrase ?? ""];

                string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                if (string.IsNullOrEmpty(resultat))
                    return _L["SaveErrorEmptyResponse"];
                ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                if (apsResp == null)
                    return _L["SaveErrorInvalidResponse"];
                if (!string.IsNullOrEmpty(apsResp.ErrorCode))
                    return !string.IsNullOrEmpty(apsResp.ErrorMessage) ? apsResp.ErrorMessage : apsResp.ErrorCode;

                bool ok = JsonSerializer.Deserialize<bool>(apsResp.ReturnValue);
                if (!ok)
                    return _L["SaveErrorFailed"];
                await InvalidateFacturesCache(userName).ConfigureAwait(false);
                return string.Empty;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.SaveDocumentAsync a échoué (userName={UserName})", userName);
                return ex.Message;
            }
        }
        /// <summary>
        ///
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="idDoc"></param>
        /// <param name="nameModelDoc"></param>
        /// <returns></returns>
        public async Task<ApsDoc?> GetDocAsync(string userName, string idDoc, string nameModelDoc)
        {
            try
            {
                if (QueryClient == null)
                    return null;

                ApsAction apsAct = new ApsAction
                {
                    Action = "GetDoc",
                    Author = userName
                };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "[CodeFour]", Value = CodeFour }); //JR 2025-10-03
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "IdDoc", Value = idDoc });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "NameModelDoc", Value = nameModelDoc });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    string resultat = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (string.IsNullOrEmpty(resultat))
                        return null;
                    ApsResponse? apsResp = JsonSerializer.Deserialize<ApsResponse>(resultat);
                    if (apsResp != null && string.IsNullOrEmpty(apsResp.ErrorCode))
                    {
                        return JsonSerializer.Deserialize<ApsDoc>(apsResp.ReturnValue);
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.GetDocAsync a échoué (userName={UserName}, idDoc={IdDoc})", userName, idDoc);
                return null;
            }
        }
        /// <summary>
        ///
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="idObj"></param>
        /// <param name="fieldNames"></param>
        /// <returns></returns>
        public async Task<byte[]?> GetFileAsync(string userName, string idObj, string fieldNames)
        {
            try
            {
                if (QueryClient == null)
                    return null;

                ApsAction apsAct = new ApsAction
                {
                    Action = "GetFile",
                    Author = userName
                };
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "[CodeFour]", Value = CodeFour }); //JR 2025-10-03
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "IdObj", Value = idObj });
                apsAct.KeyValues.Add(new ApsKeyValue { Name = "FieldNames", Value = fieldNames });
                HttpResponseMessage response = await QueryClient.PostAsJsonAsync("?Run", apsAct).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
                }
                return null;
            }
            catch (Exception ex)
            {
                _Logger.LogWarning(ex, "AppQueryService.GetFileAsync a échoué (userName={UserName}, idObj={IdObj})", userName, idObj);
                return null;
            }
        }
        #endregion //Facture


    }
}
