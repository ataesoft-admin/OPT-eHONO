using eHONO.Components.Account.Pages.Manage;
using eHONO.Data;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.Http;
using System.Net.Http;
using System.Text.Json;

namespace eHONO.Services
{
    public class UserSession
    {
        private readonly ISessionIdService _SessionIdService;
        private readonly ISessionStorageService _SessionStorage;
        private bool isInitialized = false;
        // Données utilisateur
        public string? UserDisplayName { get; set; }
        //public bool IsInitialized { get; set; }

        public UserSession(ISessionIdService SessionIdService, ISessionStorageService SessionStorage)
        {
            _SessionIdService = SessionIdService;
            _SessionStorage = SessionStorage;
            InitializeMe();
        }
        public void InitializeMe()
        {
            if (isInitialized)
                return;
            string sessionID = _SessionIdService.GetOrCreateSessionId();
            UserDisplayName = _SessionStorage.GetParameter(sessionID, "UserDisplayName");
        }
        
        public void SetUserDisplayName(string displayName)
        {
            if (UserDisplayName == displayName)
                return;
            UserDisplayName = displayName;
            string sessionID = _SessionIdService.GetOrCreateSessionId();
            _SessionStorage.SetParameter(sessionID, "UserDisplayName", UserDisplayName);
        }
        public void ClearSession()
        {
            UserDisplayName = null;
            string sessionID = _SessionIdService.GetOrCreateSessionId();
            _SessionStorage.ClearSessionAsync(sessionID);
        }
    }

}
