using ProjetIntegration.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProjetIntegration.Data;
using ProjetIntegration.Services;
using Microsoft.Extensions.Options;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<EmailService>();

builder.Services.AddAuthentication(AuthConstant.Scheme)
    .AddCookie(AuthConstant.Scheme, options =>
    {
        options.Cookie.Name = AuthConstant.CookieName;
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/denied";
        options.Cookie.HttpOnly = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(1);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();
//builder.Services.AddScoped<IPasswordHasher<Utilisateur>, PasswordHasher<Utilisateur>>();
//builder.Services.AddScoped<IdentityRedirectManager>();

//builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

//builder.Services.AddAuthentication(options =>
//    {
//        options.DefaultScheme = IdentityConstants.ApplicationScheme;
//        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
//    })
//    .AddIdentityCookies();

//builder.Services.AddIdentityCore<ApplicationUser>(options =>
//{
//    options.SignIn.RequireConfirmedAccount = true;
//    options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
//})
//.AddEntityFrameworkStores<AppDbContext>()
//.AddSignInManager()
//.AddDefaultTokenProviders();

//builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();// C'est bon

// register services
builder.Services.AddRazorPages();
builder.Services.AddScoped<LogService>();
builder.Services.AddScoped<UtilisateurService>();

builder.Services.AddScoped<ActiviteService>();
builder.Services.AddScoped<CategorieService>();
builder.Services.AddScoped<EventNotifierService>();
builder.Services.AddScoped<OrganizationService>();
builder.Services.AddSignalR();
builder.Services.AddHostedService<ExpirationOffreListeAttenteService>();


builder.Services.AddScoped<CitoyenService>();
builder.Services.AddScoped<InscriptionService>();
builder.Services.AddScoped<ActivationCompteService>();
builder.Services.AddHttpClient<GeocodingService>();
builder.Services.AddHttpClient<AddressSuggestionService>();

// Setup de la connexion à la BD
builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(
            builder.Configuration.GetConnectionString("DefaultConnection"))));

var app = builder.Build();

// ### TEST CONNEXION BD ###
await using (var scope = app.Services.CreateAsyncScope())
{
    var dbFactory = scope.ServiceProvider
        .GetRequiredService<IDbContextFactory<AppDbContext>>();

    await using var db = await dbFactory.CreateDbContextAsync();

    await db.Database.OpenConnectionAsync();

    Console.WriteLine("DATABASE CONNECTION SUCCESSFUL");

    await db.Database.CloseConnectionAsync();
}

// ### SIGNALR SERVICES ###
app.MapRazorPages();
app.MapGet("/", () => Results.Redirect("/home"));
app.MapHub<ActiviteHub>("/hubs/home");
app.MapHub<ActiviteHub>("/hubs/livetest");



// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseHttpsRedirection();


app.UseAuthentication();
app.UseAuthorization();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

//app.MapAdditionalIdentityEndpoints();

app.Run();
