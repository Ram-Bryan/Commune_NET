using System.Data.Common;
using System.Security.Claims;
using ApjCore.Utilitaire;
using commune.Data;
using commune.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LogementEntity = commune.Logement;

namespace Commune.War.Pages.Logements;

public sealed class SaisieModel : PageModel
{
    [BindProperty]
    public string Id { get; set; }

    [BindProperty]
    public string Idfokontany { get; set; }

    [BindProperty]
    public string Nom { get; set; }

    [BindProperty]
    public double? Longitude { get; set; }

    [BindProperty]
    public double? Latitude { get; set; }

    public bool EstModification => !string.IsNullOrWhiteSpace(Id);
    public string Erreur { get; set; }
    public List<commune.FokontanyLib> Fokontanys { get; private set; } = new();

    public void OnGet(string id = null)
    {
        using DbConnection connection = new UtilDB().GetConn();
        Fokontanys = new ReferenceService().Fokontanys(connection);
        if (string.IsNullOrWhiteSpace(id)) return;
        LogementEntity existant = Db.QueryFirst<LogementEntity>(connection,
            "SELECT id, idfokontany, nom, longitude, latitude FROM logement WHERE id = ?", id);
        if (existant == null) return;
        Id = existant.id;
        Idfokontany = existant.idfokontany;
        Nom = existant.nom;
        Longitude = existant.longitude;
        Latitude = existant.latitude;
    }

    public IActionResult OnPost()
    {
        using (DbConnection referenceConnection = new UtilDB().GetConn())
        {
            Fokontanys = new ReferenceService().Fokontanys(referenceConnection);
        }

        if (string.IsNullOrWhiteSpace(Idfokontany))
        {
            Erreur = "Le fokontany est obligatoire.";
            return Page();
        }
        if (Longitude.HasValue != Latitude.HasValue)
        {
            Erreur = "Renseignez la longitude et la latitude ensemble, ou laissez les deux vides.";
            return Page();
        }
        if (Longitude is < -180 or > 180 || Latitude is < -90 or > 90)
        {
            Erreur = "Coordonnées hors des bornes WGS84.";
            return Page();
        }

        string user = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0";
        using DbConnection connection = Db.Open(out UtilDB database, true);
        try
        {
            LogementEntity entite;
            if (string.IsNullOrWhiteSpace(Id))
            {
                entite = new LogementEntity
                {
                    idfokontany = Idfokontany,
                    nom = Nom?.Trim(),
                    longitude = Longitude,
                    latitude = Latitude
                };
                entite.createObject(user, connection);
                Id = entite.id;
            }
            else
            {
                entite = Db.QueryFirst<LogementEntity>(connection,
                    "SELECT id, idfokontany, nom, longitude, latitude FROM logement WHERE id = ?", Id)
                    ?? throw new InvalidOperationException("Logement introuvable.");
                entite.idfokontany = Idfokontany;
                entite.nom = Nom?.Trim();
                entite.longitude = Longitude;
                entite.latitude = Latitude;
                entite.updateObject(user, connection);
            }
            database.valider();
            TempData["Message"] = "Logement enregistré.";
            return RedirectToPage("Fiche", new { id = Id });
        }
        catch (Exception ex)
        {
            database.annuler();
            Erreur = ex.Message;
            return Page();
        }
    }
}
