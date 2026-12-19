using System.Security.Claims;
using free_online_course_registration_managment_system.Data;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages(options => {
    options.Conventions.AuthorizeFolder("/Admin", "AdminOnly");
    options.Conventions.AuthorizeFolder("/Account", "SignedIn");
    options.Conventions.AllowAnonymousToPage("/Login");
    options.Conventions.AllowAnonymousToPage("/Register");
    options.Conventions.AllowAnonymousToPage("/Index");
    options.Conventions.AllowAnonymousToPage("/Courses");
    options.Conventions.AllowAnonymousToPage("/Error");
});
builder.Services.AddAuthorization(o => {
    o.AddPolicy("AdminOnly", p => p.RequireAuthenticatedUser().RequireRole("Admin"));
    o.AddPolicy("SignedIn", p => p.RequireAuthenticatedUser());
});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o => {
    o.LoginPath = "/Login"; o.AccessDeniedPath = "/AccessDenied";
    o.Cookie.Name = "FOCRMS.Auth"; o.Cookie.HttpOnly = true; o.Cookie.IsEssential = true;
    o.Cookie.SameSite = SameSiteMode.Lax; o.SlidingExpiration = true; o.ExpireTimeSpan = TimeSpan.FromHours(8);
});
builder.Services.AddAntiforgery(o => o.Cookie.Name = "FOCRMS.AntiForgery");
builder.Services.AddSingleton<AppDb>();
var app = builder.Build();
var db = app.Services.GetRequiredService<AppDb>();
await db.InitializeAsync();
var email = Environment.GetEnvironmentVariable("FOCRMS_ADMIN_EMAIL");
var password = Environment.GetEnvironmentVariable("FOCRMS_ADMIN_PASSWORD");
if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password)) await db.CreateFirstAdminAsync(email, password);
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Error"); app.UseHsts(); }
app.UseHttpsRedirection(); app.UseStaticFiles(); app.UseRouting(); app.UseAuthentication(); app.UseAuthorization(); app.MapRazorPages(); app.Run();
