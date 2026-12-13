using System.Data.Common;
using System.Security.Claims;
using ApjCore.Utilitaire;
using commune.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Oracle.ManagedDataAccess.Client;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AllowAnonymousToPage("/Login");
});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

string oracleConnection = Environment.GetEnvironmentVariable("APJ_ORACLE_CONNECTION_STRING")
    ?? builder.Configuration.GetConnectionString("Oracle")
    ?? string.Empty;
if (string.IsNullOrWhiteSpace(oracleConnection))
{
    throw new InvalidOperationException(
        "Oracle is not configured. Set APJ_ORACLE_CONNECTION_STRING or ConnectionStrings:Oracle.");
}

UtilDB.ConnectionFactory = () => new OracleConnection(oracleConnection);

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.MapGet("/logout", async (HttpContext context) =>
{
    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Redirect("/login");
});

app.MapGet("/geo/communes", () =>
{
    using DbConnection connection = new UtilDB().GetConn();
    string json = new GeoService().CommunesGeoJson(connection);
    return Results.Text(json, "application/json");
});

app.MapGet("/geo/fokontany", (string idCommune) =>
{
    using DbConnection connection = new UtilDB().GetConn();
    string json = new GeoService().FokontanyGeoJson(connection, idCommune);
    return Results.Text(json, "application/json");
});

app.MapGet("/geo/logements", (string idFokontany) =>
{
    using DbConnection connection = new UtilDB().GetConn();
    string json = new GeoService().LogementsGeoJson(connection, idFokontany);
    return Results.Text(json, "application/json");
});

app.Run();
