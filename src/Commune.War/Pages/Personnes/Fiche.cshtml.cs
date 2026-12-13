using System.Data.Common;
using System.Security.Claims;
using ApjCore.Utilitaire;
using commune.Data;
using commune.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Commune.War.Pages.Personnes;

public sealed class FicheModel : PageModel
{
    public PersonneFiche Fiche { get; private set; }

    public void OnGet(string id)
    {
        using DbConnection connection = new UtilDB().GetConn();
        Fiche = new PersonneService().Fiche(connection, id);
    }

    public IActionResult OnPostDelete(string id)
    {
        string user = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0";
        try
        {
            using DbConnection connection = Db.Open(out UtilDB database, true);
            try
            {
                new PersonneService().Delete(connection, id, user);
                database.valider();
                TempData["Message"] = "Personne supprimée.";
                return RedirectToPage("Index");
            }
            catch
            {
                database.annuler();
                throw;
            }
        }
        catch (Exception ex)
        {
            TempData["Erreur"] = ex.Message;
            return RedirectToPage("Fiche", new { id });
        }
    }
}
