using System.Data.Common;
using System.Security.Claims;
using ApjCore.Utilitaire;
using commune.Data;
using commune.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CommuneEntity = commune.Commune;

namespace Commune.War.Pages.Communes;

public sealed class FicheModel : PageModel
{
    public CommuneEntity Commune { get; private set; }
    public List<FokontanyRow> Fokontanys { get; private set; } = new();
    public string GeoJson { get; private set; }

    public void OnGet(string id)
    {
        Load(id);
    }

    public IActionResult OnPostDelete(string id)
    {
        using DbConnection connection = Db.Open(out UtilDB database, true);
        try
        {
            CommuneEntity entite = Db.QueryFirst<CommuneEntity>(connection,
                "SELECT id, nom FROM commune WHERE id = ?", id);
            if (entite == null)
                throw new InvalidOperationException("Commune introuvable.");
            int references = Convert.ToInt32(Db.Scalar(connection,
                "SELECT COUNT(*) FROM fokontany WHERE idcommune = ?", id) ?? 0);
            if (references > 0)
                throw new InvalidOperationException("Suppression impossible : cette commune contient encore des fokontany.");
            string user = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0";
            entite.deleteToTableWithHisto(user, connection);
            database.valider();
            TempData["Message"] = "Commune supprimée.";
            return RedirectToPage("Index");
        }
        catch (Exception ex)
        {
            database.annuler();
            TempData["Erreur"] = ex.Message;
            return RedirectToPage("Fiche", new { id });
        }
    }

    private void Load(string id)
    {
        using DbConnection connection = new UtilDB().GetConn();
        Commune = Db.QueryFirst<CommuneEntity>(connection, "SELECT id, nom FROM commune WHERE id = ?", id);
        if (Commune == null) return;
        GeoJson = new GeoService().ReadGeometry(connection, "commune", id);
        Fokontanys = Db.Query<FokontanyRow>(connection,
            "SELECT f.id, f.nom, CASE WHEN f.geojson IS NOT NULL THEN 1 ELSE 0 END AS ageo " +
            "FROM fokontany f WHERE f.idcommune = ? ORDER BY f.nom", id);
    }
}

public sealed class FokontanyRow
{
    public string id { get; set; }
    public string nom { get; set; }
    public int ageo { get; set; }
}
