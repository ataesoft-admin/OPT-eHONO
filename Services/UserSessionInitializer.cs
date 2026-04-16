using eHONO.Data;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace eHONO.Services
{
    public class UserSessionInitializer
    {
        private readonly UserSession _userSession;
        //private readonly AuthenticationStateProvider _authStateProvider;
        //private readonly UserManager<ApplicationUser> _userManager;
        //private readonly AppQueryService _appQueryService;
        private bool _isInitializing = false;

        public UserSessionInitializer(
            UserSession userSession
            //,AuthenticationStateProvider authStateProvider,
            //UserManager<ApplicationUser> userManager,
            //AppQueryService appQueryService
            )
        {
            _userSession = userSession;
            //_authStateProvider = authStateProvider;
            //_userManager = userManager;
            //_appQueryService = appQueryService;
            _ = InitializeAsync();//JR
        }

        public async Task InitializeAsync()
        {
            // Éviter les initialisations multiples
            if (_isInitializing)
                return;

            _isInitializing = true;

            try
            {
                // D'abord, essayer de charger depuis le storage
                await _userSession.LoadAsync();

                // Si déjà initialisée, vérifier que l'utilisateur est toujours authentifié
                if (_userSession.IsInitialized)
                {
                    //var authState = await _authStateProvider.GetAuthenticationStateAsync();
                    //var user = authState.User;

                    //// Si l'utilisateur stocké correspond à l'utilisateur authentifié, on garde la session
                    //if (user?.Identity?.IsAuthenticated == true)
                    //{
                    //    var currentUserId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                    //    if (currentUserId == _userSession.UserId)
                    //    {
                    //        return; // Session valide, on garde
                    //    }
                    //}

                    // Sinon, on nettoie
                    await _userSession.ClearAsync();
                }

                // Initialiser depuis Identity
                //var authState2 = await _authStateProvider.GetAuthenticationStateAsync();
                //var user2 = authState2.User;

                //if (user2?.Identity?.IsAuthenticated == true)
                //{
                //    var userId = user2.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                //    if (!string.IsNullOrEmpty(userId))
                //    {
                //        var appUser = await _userManager.FindByIdAsync(userId);

                //        if (appUser != null)
                //        {
                //            var roles = (await _userManager.GetRolesAsync(appUser)).ToList();
                //            var orgId = await _appQueryService.GetUserOrganizationIdAsync(userId);

                //            await _userSession.InitializeAsync(
                //                appUser.Id,
                //                appUser.UserName,
                //                appUser.Email,
                //                roles,
                //                orgId
                //            );
                //        }
                //    }
                //}
            }
            finally
            {
                _isInitializing = false;
            }
        }
    }
}
