using eHONO.Components;
using eHONO.Components.Account;
using eHONO.Data;
using eHONO.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.WebUtilities;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Localisation
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityUserAccessor>();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

// Ajouter le service de session storage avec LiteDB
builder.Services.AddSingleton<ISessionStorageService, SessionStorageService>();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".MyApp.Session";
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
}); //JR

// Persiste les clés Data Protection dans le volume Docker (cf. Dockerfile) pour que les tokens
// (reset password, confirmation email...) restent valides après un redémarrage/recréation du conteneur.
if (OperatingSystem.IsLinux())
{
    builder.Services.AddDataProtection()
        .SetApplicationName("eHONO")
        .PersistKeysToFileSystem(new DirectoryInfo("/root/.aspnet/DataProtection-Keys"));
}

// Ajouter HttpContextAccessor pour le CustomSignInManager
builder.Services.AddHttpContextAccessor();

// Ajouter le service pour g�rer l'ID de session
builder.Services.AddScoped<ISessionIdService, SessionIdService>();

// Configuration des options Identity
builder.Services.Configure<IdentityOptions>(options =>
{
    // Default Password settings.
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 10;
    options.Password.RequiredUniqueChars = 1;
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedAccount = false;
});

// Configuration de l'authentification d'abord
builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();

// Ensuite, ajout d'Identity avec les stores personnalis�s
builder.Services.AddIdentityCore<ApplicationUser>()
    .AddRoles<AvanteamRole>()
    .AddDefaultTokenProviders();

// JR
builder.Services.AddScoped<UserSession>();
//builder.Services.AddScoped<UserSessionInitializer>();
builder.Services.AddHttpClient();
builder.Services.AddScoped<AppQueryService>();//builder.Services.AddScoped<IAppQueryService, AppQueryService>();


// Services Identity requis pour .NET 9
builder.Services.AddScoped<ISecurityStampValidator, SecurityStampValidator<ApplicationUser>>();
//builder.Services.AddScoped<ITwoFactorSecurityStampValidator, TwoFactorSecurityStampValidator<ApplicationUser>>();
builder.Services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, UserClaimsPrincipalFactory<ApplicationUser, AvanteamRole>>();

// Services Identity personnalis�s
builder.Services.AddScoped<IUserStore<ApplicationUser>, UserStore>();
builder.Services.AddScoped<IRoleStore<AvanteamRole>, RoleStore>();
builder.Services.AddScoped<SignInManager<ApplicationUser>, CustomSignInManager>();

builder.Services.AddScoped<FactureService>();
//EmailSender
builder.Services.AddScoped<IEmailSender<ApplicationUser>, ApsEmailSender>();
//==== JR: FIN ======

var app = builder.Build();


// Activer la session AVANT les endpoints
app.UseSession(); //JR
// Ajouter le middleware personnalis�
//app.UseMiddleware<SessionInitializationMiddleware>();

// Cultures support�es
var supportedCultures = new[]
{
    new CultureInfo("fr"),
    new CultureInfo("en")
};

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("fr"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
    // Les providers par défaut (QueryString → Cookie → Accept-Language) sont conservés
});

// Endpoint pour changer la culture via cookie (appelé par LanguageSwitcher)
app.MapGet("/api/culture/set", (string culture, string redirectUri, HttpContext ctx) =>
{
    var supported = new[] { "fr", "en" };
    if (!supported.Contains(culture))
        return Results.BadRequest();

    ctx.Response.Cookies.Append(
        CookieRequestCultureProvider.DefaultCookieName,
        CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
        new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1), IsEssential = true }
    );
    // Garantir un chemin local même si l'appelant envoie une URL absolue
    var localPath = Uri.TryCreate(redirectUri, UriKind.Absolute, out var abs)
        ? abs.PathAndQuery
        : redirectUri;
    if (string.IsNullOrEmpty(localPath) || localPath[0] != '/') localPath = "/" + localPath;
    return Results.LocalRedirect(localPath);
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // HSTS uniquement hors conteneur (géré par le reverse proxy en production Docker)
    if (!app.Environment.IsEnvironment("Docker"))
        app.UseHsts();
}

// HTTPS redirect désactivé en conteneur (géré par le reverse proxy)
if (app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

// Add authentication and authorization middleware
app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();

// Retourne le lien de réinitialisation de mot de passe pour un utilisateur donné.
// Accessible aux applications externes via la clé API configurée dans ApiKeys.
app.MapPost("/api/account/password-reset-link", async (
    PasswordResetRequest req,
    UserManager<ApplicationUser> userManager,
    ISessionStorageService sessionStorage,
    ISessionIdService sessionIdService,
    IConfiguration configuration,
    HttpContext ctx) =>
{
    // Validation de la clé API (comparaison en temps constant)
    if (!ctx.Request.Headers.TryGetValue("X-Api-Key", out var providedKey))
        return Results.Unauthorized();

    var providedBytes = Encoding.UTF8.GetBytes(providedKey.ToString());
    var isValid = configuration.GetSection("ApiKeys")
        .GetChildren()
        .Any(k =>
        {
            var validBytes = Encoding.UTF8.GetBytes(k.Value ?? "");
            return providedBytes.Length == validBytes.Length
                && CryptographicOperations.FixedTimeEquals(providedBytes, validBytes);
        });
    if (!isValid)
        return Results.Unauthorized();

    var user = await userManager.FindByEmailAsync(req.Email);
    if (user is null)
        return Results.NotFound(new { error = "Utilisateur introuvable." });

    // AppName : priorité au paramètre fourni, sinon lecture depuis la session courante
    string appName = req.AppName
        ?? sessionStorage.GetParameter(sessionIdService.GetOrCreateSessionId(), "CurrentAppName")
        ?? "";

    var code = await userManager.GeneratePasswordResetTokenAsync(user);
    code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

    var scheme = ctx.Request.Headers.TryGetValue("X-Forwarded-Proto", out var proto)
        ? proto.ToString().Split(',')[0].Trim()
        : ctx.Request.Scheme;
    var baseUrl = $"{scheme}://{ctx.Request.Host}";
    var resetLink = $"{baseUrl}/Account/ResetPassword?code={Uri.EscapeDataString(code)}&app={Uri.EscapeDataString(appName)}";

    return Results.Ok(new { resetLink });
})
.AllowAnonymous();

app.Run();

record PasswordResetRequest(string Email, string? AppName = null);
