using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using TechUnited.Monitor.Components;
using TechUnited.Monitor.Components.Account;
using TechUnited.Monitor.Controllers;
using TechUnited.Monitor.Data;
using TechUnited.Monitor.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. DATABASE CONFIGURATION
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Register the Factory (This also registers the DbContext for you!)
builder.Services.AddPooledDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Register the DbContext to use the factory for its own creation
// This ensures Identity and your Seeding logic work perfectly
builder.Services.AddScoped<ApplicationDbContext>(p =>
    p.GetRequiredService<IDbContextFactory<ApplicationDbContext>>().CreateDbContext());

// 2. IDENTITY & SECURITY SETUP
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => {
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddScoped<IdentityUserAccessor>();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthorization();

// 3. AI CONFIGURATION (Ollama + RTX 4080)
var ollamaEndpoint = builder.Configuration["Ollama:Endpoint"] ?? "http://10.0.0.103:11444";
var ollamaModel = builder.Configuration["Ollama:DefaultModel"] ?? "qwen2.5-coder:14b";

builder.Services.AddSingleton<IChatClient>(new OllamaChatClient(
    new Uri(ollamaEndpoint),
    ollamaModel));

// 4. CUSTOM SERVICES & MONITORING
builder.Services.AddScoped<AdService>();
builder.Services.AddScoped<NetworkMonitorService>();

// --- ADDED FOR AGENT MONITORING ---
builder.Services.AddControllers()
    .AddApplicationPart(typeof(TechUnited.Monitor.Controllers.BeaconController).Assembly);// Required for the Beacon API
builder.Services.AddHostedService<AITriageService>(); // Background worker to analyze dead nodes
// ----------------------------------

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// 5. AUTOMATIC FULL ADMIN SEEDING
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

    var adminEmail = "admin@techunited.net";
    var adminRole = "Admin";

    if (!await roleManager.RoleExistsAsync(adminRole))
    {
        await roleManager.CreateAsync(new IdentityRole(adminRole));
    }

    var user = await userManager.FindByEmailAsync(adminEmail);
    if (user == null)
    {
        user = new ApplicationUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
        await userManager.CreateAsync(user, "Se@ttle1");
    }

    if (!await userManager.IsInRoleAsync(user, adminRole))
    {
        await userManager.AddToRoleAsync(user, adminRole);
    }
}

// 6. MIDDLEWARE PIPELINE
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

// app.UseHttpsRedirection();  <-- COMMENT THIS OUT
app.UseStaticFiles();
app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

// --- ADDED FOR API SUPPORT ---
app.MapControllers(); // Maps http://10.0.0.33/api/beacon
// -----------------------------

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();