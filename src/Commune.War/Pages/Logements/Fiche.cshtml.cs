using System.Data.Common;
using System.Security.Claims;
using ApjCore.Utilitaire;
using commune.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LogementEntity = commune.Logement;

namespace Commune.War.Pages.Logements;

public sealed class FicheModel : PageModel
{
    public LogementEntity Logement { get; private set; }
    public string IdCommune { get; private set; }
    public string Fokontanylib { get; private set; }
    public string Communelib { get; private set; }
    public List<ResidentRow> Residents { get; private set; } = new();

    public void OnGet(string id)
    {
        Load(id);
    }

    public IActionResult OnPostDelete(string id)
    {
        using DbConnection connection = Db.Open(out UtilDB database, true);
        try
        {
            LogementEntity entite = Db.QueryFirst<LogementEntity>(connection,
                "SELECT id, idfokontany, nom, longitude, latitude FROM logement WHERE id = ?", id);
            if (entite == null) throw new InvalidOperationException("Logement introuvable.");
            int residences = Convert.ToInt32(Db.Scalar(connection,
                "SELECT COUNT(*) FROM residence WHERE idlogement = ?", id) ?? 0);
            if (residences > 0)
                throw new InvalidOperationException("Suppression impossible : ce logement est référencé par l'historique des résidences.");
            int actes = Convert.ToInt32(Db.Scalar(connection,
                "SELECT COUNT(*) FROM acte WHERE idlogement = ?", id) ?? 0);
            if (actes > 0)
                throw new InvalidOperationException("Suppression impossible : ce logement est utilisé comme destination par un acte.");
            string user = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0";
            entite.deleteToTableWithHisto(user, connection);
            database.valider();
            TempData["Message"] = "Logement supprimé.";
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
        Logement = Db.QueryFirst<LogementEntity>(connection,
            "SELECT id, idfokontany, nom, longitude, latitude FROM logement WHERE id = ?", id);
        if (Logement == null) return;
        LogementRow infos = Db.QueryFirst<LogementRow>(connection,
            "SELECT f.idcommune, f.nom AS fokontanylib, c.nom AS communelib " +
            "FROM fokontany f JOIN commune c ON c.id = f.idcommune WHERE f.id = ?", Logement.idfokontany);
        IdCommune = infos?.idcommune;
        Fokontanylib = infos?.fokontanylib;
        Communelib = infos?.communelib;
        Residents = Db.Query<ResidentRow>(connection,
            "SELECT p.id, p.nom || ' ' || p.prenom AS nomcomplet, p.statutlib, r.datedebut " +
            "FROM residence_actuelle r JOIN personne_lib p ON p.id = r.idpersonne " +
            "WHERE r.idlogement = ? ORDER BY p.nom, p.prenom", id);
    }
}

public sealed class ResidentRow
{
    public string id { get; set; }
    public string nomcomplet { get; set; }
    public string statutlib { get; set; }
    public DateTime? datedebut { get; set; }
}
