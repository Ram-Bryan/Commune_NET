using System.Data.Common;
using System.Security.Claims;
using ApjCore.Utilitaire;
using commune.Data;
using commune.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FokontanyEntity = commune.Fokontany;

namespace Commune.War.Pages.Fokontany;

public sealed class FicheModel : PageModel
{
    public FokontanyEntity Fokontany { get; private set; }
    public string Communelib { get; private set; }
    public List<LogementRow> Logements { get; private set; } = new();

    public void OnGet(string id)
    {
        Load(id);
    }

    public IActionResult OnPostDelete(string id)
    {
        using DbConnection connection = Db.Open(out UtilDB database, true);
        try
        {
            FokontanyEntity entite = Db.QueryFirst<FokontanyEntity>(connection,
                "SELECT id, idcommune, nom FROM fokontany WHERE id = ?", id);
            if (entite == null) throw new InvalidOperationException("Fokontany introuvable.");
            int references = Convert.ToInt32(Db.Scalar(connection,
                "SELECT COUNT(*) FROM logement WHERE idfokontany = ?", id) ?? 0);
            if (references > 0)
                throw new InvalidOperationException("Suppression impossible : ce fokontany contient encore des logements.");
            string user = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0";
            entite.deleteToTableWithHisto(user, connection);
            database.valider();
            TempData["Message"] = "Fokontany supprimé.";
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
        Fokontany = Db.QueryFirst<FokontanyEntity>(connection,
            "SELECT id, idcommune, nom FROM fokontany WHERE id = ?", id);
        if (Fokontany == null) return;
        Communelib = Db.Scalar<string>(connection, "SELECT nom FROM commune WHERE id = ?", Fokontany.idcommune);
        Logements = Db.Query<LogementRow>(connection,
            "SELECT l.id, l.nom, l.longitude, l.latitude, " +
            "(SELECT COUNT(*) FROM residence_actuelle r WHERE r.idlogement = l.id) AS nbresidents " +
            "FROM logement l WHERE l.idfokontany = ? ORDER BY l.nom", id);
    }
}

public sealed class LogementRow
{
    public string id { get; set; }
    public string nom { get; set; }
    public double? longitude { get; set; }
    public double? latitude { get; set; }
    public int nbresidents { get; set; }
}
