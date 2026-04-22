using eHONO.Components;
using eHONO.Components.Account;
using eHONO.Data;
using eHONO.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using System.Globalization;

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
builder.Services.AddScoped<IFormConfigService, FormConfigService>();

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
    options.Password.RequiredLength = 6;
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

app.Run();
