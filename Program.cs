using Google;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using YourEasyWebsite;
using YourEasyWebsite.Services;

var builder = WebApplication.CreateBuilder(args);

var authenticatedUserPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();

builder.Services.AddControllersWithViews(options =>
    {
        options.Filters.Add(new AuthorizeFilter(authenticatedUserPolicy));
    }
);

builder.Services.AddHttpContextAccessor();

builder.Services.AddTransient<ICurrentUserService, CurrentUserService>();

string host = Environment.GetEnvironmentVariable("MYSQLHOST");
string database = Environment.GetEnvironmentVariable("MYSQLDATABASE");
string user = Environment.GetEnvironmentVariable("MYSQLUSER");
string password = Environment.GetEnvironmentVariable("MYSQLPASSWORD");
string port = Environment.GetEnvironmentVariable("MYSQLPORT");

string connectionString = "";

if (builder.Environment.IsDevelopment())
{
    connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
}
else
{
    connectionString = $"Host={host};Port={port};Database={database};Username={user};Password={password};SslMode=Required;";
}

builder.Services.AddDbContext<ApplicationDBContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    )
);

builder.Services.AddSingleton<IYouTubeDataApiService, YouTubeDataApiV3Service>();

builder.Services.AddAuthentication();

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDBContext>()
.AddDefaultTokenProviders();

builder.Services.PostConfigure<CookieAuthenticationOptions>(
    IdentityConstants.ApplicationScheme,
    options =>
    {
        options.LoginPath = "/user/login";
        options.AccessDeniedPath = "/user/login";
    }
    );

builder.Services.AddTransient<IPublicSiteService, PublicSiteService>();
builder.Services.AddTransient<IEditUserSiteService, EditUserSiteService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=UserSite}/{action=Index}/{id?}")
    .WithStaticAssets();

if (!builder.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDBContext>();
        db.Database.Migrate();
    }
}


app.Run();
