using System.Net;
using System.Data.Common;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using ApjCore.Utilitaire;
using commune;
using commune.Data;
using Microsoft.AspNetCore.Mvc;
using Oracle.ManagedDataAccess.Client;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/");
    options.Conventions.AllowAnonymousToPage("/login");
    // Parité Java : les JSP n'utilisent pas de jeton CSRF et les formulaires sont
    // générés par le framework (PageInsert / PageInsertMultiple), sans champ caché.
    // Sans cela, tout POST vers module.jsp?but=apresTarif.jsp répond 400 (Bad Request).
    options.Conventions.ConfigureFilter(new IgnoreAntiforgeryTokenAttribute());
});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.Cookie.Name = "Commune.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();

string oracleConnection = Environment.GetEnvironmentVariable("APJ_ORACLE_CONNECTION_STRING")
    ?? builder.Configuration.GetConnectionString("Oracle")
    ?? string.Empty;
if (string.IsNullOrWhiteSpace(oracleConnection)
    || oracleConnection.Contains("CHANGE_ME", StringComparison.OrdinalIgnoreCase))
{
    throw new InvalidOperationException(
        "Oracle non configuré. Définissez APJ_ORACLE_CONNECTION_STRING ou ConnectionStrings:Oracle.");
}
UtilDB.ConnectionFactory = () => new OracleConnection(oracleConnection);

using (DbConnection connection = new UtilDB().GetConn())
    TypeActe.VerifierRegistre(connection);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "text/plain; charset=utf-8";
        await context.Response.WriteAsync("Erreur interne de l'application Commune.");
    }));
}
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();

app.MapPost("/logout", async (HttpContext context) =>
{
    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Redirect("/login");
});

app.MapGet("/autocomplete", (HttpRequest request) =>
{
    string libelle = request.Query["libelle"].ToString();
    string nomTable = request.Query["nomTable"].ToString();
    string classe = request.Query["classe"].ToString();
    string colFiltre = request.Query["colFiltre"].ToString();
    string valeur = request.Query["valeur"].ToString();
    string affiche = request.Query["affiche"].ToString();
    string champRetour = request.Query["champRetour"].ToString();
    string aWhere = request.Query["ac_Where"].ToString();
    bool useMotcle = bool.TryParse(request.Query["useMotcle"].ToString(), out bool motcle) && motcle;
    bool isPrecis = bool.TryParse(request.Query["isPrecis"].ToString(), out bool precis) && precis;
    bool isPropre = bool.TryParse(request.Query["isPropre"].ToString(), out bool propre) && propre;

    string json = isPropre
        ? web.servlet.AutoComplete.getContenuPropre(libelle, nomTable, classe, colFiltre, valeur, affiche, useMotcle, champRetour, aWhere)
        : isPrecis
            ? web.servlet.AutoComplete.getContenuPrecis(libelle, nomTable, classe, colFiltre, valeur, affiche, useMotcle, champRetour, aWhere)
            : web.servlet.AutoComplete.getContenu(libelle, nomTable, classe, colFiltre, valeur, affiche, useMotcle, champRetour, aWhere);

    return Results.Content(json, "application/json", System.Text.Encoding.UTF8);
}).RequireAuthorization();

app.MapGet("/geo/communes", () =>
{
    using var connection = new UtilDB().GetConn();
    return Results.Content(GeoJson.Communes(connection), "application/geo+json", System.Text.Encoding.UTF8);
}).RequireAuthorization();

app.MapGet("/geo/fokontany", (HttpRequest request) =>
{
    using var connection = new UtilDB().GetConn();
    return Results.Content(GeoJson.Fokontany(connection, request.Query["idCommune"]), "application/geo+json", System.Text.Encoding.UTF8);
}).RequireAuthorization();

app.MapGet("/geo/logements", (HttpRequest request) =>
{
    using var connection = new UtilDB().GetConn();
    return Results.Content(GeoJson.Logements(connection, request.Query["idFokontany"]), "application/geo+json", System.Text.Encoding.UTF8);
}).RequireAuthorization();

app.MapGet("/personnes/famille-liee", (HttpRequest request) =>
{
    string idPersonne = request.Query["idPersonne"].ToString();
    if (string.IsNullOrWhiteSpace(idPersonne)) return Results.BadRequest();
    using var connection = new UtilDB().GetConn();
    PersonneLib personne = Personne.GetLib(connection, idPersonne);
    if (personne == null) return Results.NotFound();
    var membres = string.IsNullOrWhiteSpace(personne.idlogement)
        ? new List<object>()
        : Personne.Famille(connection, idPersonne)
            .Where(membre => !membre.datedeces.HasValue && membre.idlogement == personne.idlogement)
            .GroupBy(membre => membre.idmembre, StringComparer.OrdinalIgnoreCase)
            .Select(groupe => groupe.First())
            .Select(membre => new
            {
                id = membre.idmembre,
                nomcomplet = membre.membrelib,
                lien = membre.lien
            })
            .Cast<object>()
            .ToList();
    return Results.Json(new
    {
        idlogement = personne.idlogement,
        idcommune = personne.idcommune,
        membres
    });
}).RequireAuthorization();

app.MapGet("/personnes/residence-actuelle", (HttpRequest request) =>
{
    string idPersonne = request.Query["idPersonne"].ToString();
    if (string.IsNullOrWhiteSpace(idPersonne)) return Results.BadRequest();
    using var connection = new UtilDB().GetConn();
    PersonneLib personne = Personne.GetLib(connection, idPersonne);
    if (personne == null) return Results.NotFound();
    return Results.Json(new
    {
        idlogement = personne.idlogement,
        logementlib = personne.logementlib,
        idcommune = personne.idcommune,
        communelib = personne.communelib,
        datedeces = personne.datedeces
    });
}).RequireAuthorization();

app.MapGet("/personnes/conjoint", (HttpRequest request) =>
{
    string idPersonne = request.Query["idPersonne"].ToString();
    if (string.IsNullOrWhiteSpace(idPersonne)) return Results.BadRequest();
    using var connection = new UtilDB().GetConn();
    FamilleLib conjoint = Personne.Famille(connection, idPersonne)
        .FirstOrDefault(membre => string.Equals(membre.lien, "CONJOINT", StringComparison.OrdinalIgnoreCase)
            && !membre.datedeces.HasValue);
    return Results.Json(conjoint == null
        ? new { id = (string)null, nomcomplet = (string)null }
        : new { id = conjoint.idmembre, nomcomplet = conjoint.membrelib });
}).RequireAuthorization();

app.MapGet("/personnes/relations-mariage", (HttpRequest request) =>
{
    if (ConstanteCommune.ParseOperation(request.Query["operation"]) != OperationActe.MARIAGE)
        return Results.BadRequest();
    string reference = request.Query["reference"].ToString();
    string candidate = request.Query["candidate"].ToString();
    if (string.IsNullOrWhiteSpace(reference))
        return Results.BadRequest();
    using var connection = new UtilDB().GetConn();

    if (!string.IsNullOrWhiteSpace(candidate))
    {
        return Results.Json(new
        {
            referenceMarie = Personne.AUnMariageOuvert(connection, reference),
            dejaMarie = Personne.AUnMariageOuvert(connection, candidate),
            parentEnfant = Personne.SontParentEtEnfant(connection, reference, candidate)
        });
    }

    // Contexte complet pour guider le choix dans la liste des personnes :
    // conjoint actuel, personnes déjà mariées et liens parent/enfant.
    FamilleLib conjoint = Personne.Famille(connection, reference)
        .FirstOrDefault(membre => string.Equals(membre.lien, "CONJOINT", StringComparison.OrdinalIgnoreCase)
            && !membre.datedeces.HasValue);
    List<string> dejaMaries = Db.Query<Mariage>(connection,
            "SELECT id, idconjoint1, idconjoint2, datedebut, idactedebut, idactefin FROM mariage WHERE idactefin IS NULL")
        .SelectMany(mariage => new[] { mariage.idconjoint1, mariage.idconjoint2 })
        .Where(id => !string.IsNullOrWhiteSpace(id))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();
    Personne personne = Personne.Get(connection, reference);
    List<string> enfants = Db.Query<Personne>(connection,
            "SELECT id, nom, prenom, idsexe, datenaissance, lieunaissance, idpere, idmere, datedeces " +
            "FROM personne WHERE idpere = ? OR idmere = ?", reference, reference)
        .Select(enfant => enfant.id)
        .ToList();
    List<string> parents = new[] { personne?.idpere, personne?.idmere }
        .Where(id => !string.IsNullOrWhiteSpace(id))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();
    List<string> decedes = Db.Query<Personne>(connection,
            "SELECT id, nom, prenom, idsexe, datenaissance, lieunaissance, idpere, idmere, datedeces " +
            "FROM personne WHERE datedeces IS NOT NULL")
        .Select(defunt => defunt.id)
        .ToList();

    return Results.Json(new
    {
        referenceMarie = Personne.AUnMariageOuvert(connection, reference),
        conjointId = conjoint?.idmembre,
        conjointNom = conjoint?.membrelib,
        dejaMaries,
        enfants,
        parents,
        decedes
    });
}).RequireAuthorization();

app.Run();