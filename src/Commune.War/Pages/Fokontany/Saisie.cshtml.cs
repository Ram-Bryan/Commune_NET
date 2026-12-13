using System.Data.Common;
using System.Security.Claims;
using ApjCore.Utilitaire;
using commune.Data;
using commune.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FokontanyEntity = commune.Fokontany;

namespace Commune.War.Pages.Fokontany;

public sealed class SaisieModel : PageModel
{
    [BindProperty]
    public string Id { get; set; }

    [BindProperty]
    public string Idcommune { get; set; }

    [BindProperty]
    public string Nom { get; set; }

    [BindProperty]
    public string GeoJson { get; set; }

    public bool EstModification => !string.IsNullOrWhiteSpace(Id);
    public string Erreur { get; set; }
    public List<commune.CommuneLib> Communes { get; private set; } = new();

    public void OnGet(string id = null)
    {
        using DbConnection connection = new UtilDB().GetConn();
        Communes = new ReferenceService().Communes(connection);
        if (string.IsNullOrWhiteSpace(id)) return;
        FokontanyEntity existant = Db.QueryFirst<FokontanyEntity>(connection,
            "SELECT id, idcommune, nom FROM fokontany WHERE id = ?", id);
        if (existant == null) return;
        Id = existant.id;
        Idcommune = existant.idcommune;
        Nom = existant.nom;
        GeoJson = new GeoService().ReadGeometry(connection, "fokontany", id);
    }

    public IActionResult OnPost()
    {
        using DbConnection referenceConnection = new UtilDB().GetConn();
        Communes = new ReferenceService().Communes(referenceConnection);
        if (string.IsNullOrWhiteSpace(Idcommune))
        {
            Erreur = "La commune est obligatoire.";
            return Page();
        }
        if (string.IsNullOrWhiteSpace(Nom))
        {
            Erreur = "Le nom est obligatoire.";
            return Page();
        }
        GeoService geo = new();
        if (!geo.ValidateGeometry(GeoJson, out string normalized, out string error))
        {
            Erreur = error;
            return Page();
        }

        string user = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0";
        using DbConnection connection = Db.Open(out UtilDB database, true);
        try
        {
            FokontanyEntity entite;
            if (string.IsNullOrWhiteSpace(Id))
            {
                entite = new FokontanyEntity { idcommune = Idcommune, nom = Nom.Trim() };
                entite.createObject(user, connection);
                Id = entite.id;
            }
            else
            {
                entite = Db.QueryFirst<FokontanyEntity>(connection,
                    "SELECT id, idcommune, nom FROM fokontany WHERE id = ?", Id)
                    ?? throw new InvalidOperationException("Fokontany introuvable.");
                entite.idcommune = Idcommune;
                entite.nom = Nom.Trim();
                entite.updateObject(user, connection);
            }
            geo.WriteGeometry(connection, "fokontany", Id, normalized);
            database.valider();
            TempData["Message"] = "Fokontany enregistré.";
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
