using eHONO.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Configuration;
using System.Security.Claims;

namespace eHONO.Data
{
    public class CustomSignInManager : SignInManager<ApplicationUser>
    {
        //public static QueryHttpService ApsQueryservice;
        private readonly AppQueryService _AppQueryService;

        public CustomSignInManager(UserManager<ApplicationUser> userManager, 
            IHttpContextAccessor contextAccessor, 
            IUserClaimsPrincipalFactory<ApplicationUser> claimsFactory, 
            IOptions<IdentityOptions> optionsAccessor, 
            ILogger<SignInManager<ApplicationUser>> logger, 
            IAuthenticationSchemeProvider schemes, 
            IUserConfirmation<ApplicationUser> confirmation,
            //IConfiguration configuration,
            AppQueryService appQueryService) 
            : base(userManager, contextAccessor, (IUserClaimsPrincipalFactory<ApplicationUser>)claimsFactory, optionsAccessor, logger, schemes, confirmation)
        {
            //ApsConnectionString aspConnectionString = new ApsConnectionString(configuration.GetConnectionString("AvanteamConnection") ?? "");
            //ApsQueryservice = aspConnectionString.BuildQueryHttpService();
            _AppQueryService = appQueryService;
        }
        public override Task<SignInResult> PasswordSignInAsync(string userName, string password, bool isPersistent, bool lockoutOnFailure)
        {
            //string s = await ApsQueryservice.Login(userName, password);
            //if (s != null && s.StartsWith("OK="))
            //{
            //    return SignInResult.Success;
            //}
            //return SignInResult.Failed;
            return base.PasswordSignInAsync(userName, password, isPersistent, lockoutOnFailure);
        }
        public override Task<SignInResult> PasswordSignInAsync(ApplicationUser user, string password, bool isPersistent, bool lockoutOnFailure)
        {
            return base.PasswordSignInAsync(user, password, isPersistent, lockoutOnFailure);
        }
        public override async Task<SignInResult> CheckPasswordSignInAsync(ApplicationUser user, string password, bool lockoutOnFailure)
        {
            //return Task.FromResult(SignInResult.Success);
            string s = await _AppQueryService.LoginAsync(user.UserName ?? string.Empty, password);
            if (!string.IsNullOrEmpty(s) && s.StartsWith("OK="))
            {
                user.PasswordHash = s.Substring("OK=".Length);
                //return SignInResult.Success;
            }
            //return SignInResult.Failed;
            return await base.CheckPasswordSignInAsync(user, password, lockoutOnFailure);
        }
        public override bool IsSignedIn(ClaimsPrincipal principal)
        {
            return base.IsSignedIn(principal);
        }
        public override Task<ClaimsPrincipal> CreateUserPrincipalAsync(ApplicationUser user)
        {
            return base.CreateUserPrincipalAsync(user);
        }
        public override Task SignOutAsync()
        {
            return base.SignOutAsync();
        }
        public override Task RefreshSignInAsync(ApplicationUser user)
        {
            return base.RefreshSignInAsync(user);
        }
    }
}
