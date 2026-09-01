using ProjetIntegration.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using ProjetIntegration.Components.Account;
using Microsoft.EntityFrameworkCore;
using ProjetIntegration.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();

builder.Services.AddScoped<IdentityRedirectManager>();

builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
    options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddSignInManager()
.AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();




builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(
            builder.Configuration.GetConnectionString("DefaultConnection"))));

/* ### EXEMPLE INTÉGRATION DANS RAZOR ###
@inject IDbContextFactory<AppDbContext> DbFactory

@code{
    await using var db = await DbFactory.CreateDbContextAsync();

    var activities = await db.Activities
        .Include(a => a.Inscriptions)
        .ToListAsync();
}
*/

var app = builder.Build();

// ### TEST BD ###
/*await using (var scope = app.Services.CreateAsyncScope())
{
    var dbFactory = scope.ServiceProvider
        .GetRequiredService<IDbContextFactory<AppDbContext>>();

    await using var db = await dbFactory.CreateDbContextAsync();

    await db.Database.OpenConnectionAsync();

    Console.WriteLine("DATABASE CONNECTION SUCCESSFUL");

    await db.Database.CloseConnectionAsync();
}*/



try
{
    await using var scope = app.Services.CreateAsyncScope();

    var dbFactory = scope.ServiceProvider
        .GetRequiredService<IDbContextFactory<AppDbContext>>();

    await using var db = await dbFactory.CreateDbContextAsync();

    await db.Database.OpenConnectionAsync();

    Console.WriteLine("🎉 DATABASE CONNECTION SUCCESSFUL!");

    await db.Database.CloseConnectionAsync();
}
catch (Exception ex)
{
    Console.WriteLine("💀 DATABASE CONNECTION FAILED:");
    Console.WriteLine(ex.ToString());
}




// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapAdditionalIdentityEndpoints();;

app.Run();
