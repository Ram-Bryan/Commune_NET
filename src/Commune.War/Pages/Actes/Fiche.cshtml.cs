using System.Data.Common;
using System.Security.Claims;
using ApjCore.Utilitaire;
using commune.Data;
using commune.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Commune.War.Pages.Actes;

public sealed class FicheModel : PageModel
{
    public commune.ActeLib Acte { get; private set; }
    public List<commune.PersonneLib> Personnes { get; private set; } = new();
    public string LogementLib { get; private set; }

    public void OnGet(string id)
    {
        Load(id);
    }

    public IActionResult OnPostViser(string id)
    {
        string user = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0";
        try
        {
            List<string> avertissements = new ActeService().Viser(id, user);
            TempData["Message"] = "Acte visé : les effets ont été appliqués.";
            if (avertissements.Count > 0)
                TempData["Avertissement"] = string.Join(" ", avertissements);
            return RedirectToPage("Fiche", new { id });
        }
        catch (Exception ex)
        {
            TempData["Erreur"] = ex.Message;
            return RedirectToPage("Fiche", new { id });
        }
    }

    public IActionResult OnPostDelete(string id)
    {
        string user = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0";
        try
        {
            new ActeService().Delete(id, user);
            TempData["Message"] = "Acte supprimé.";
            return RedirectToPage("Index");
        }
        catch (Exception ex)
        {
            TempData["Erreur"] = ex.Message;
            return RedirectToPage("Fiche", new { id });
        }
    }

    private void Load(string id)
    {
        using DbConnection connection = new UtilDB().GetConn();
        ActeService service = new();
        Acte = service.Get(connection, id);
        if (Acte == null) return;
        Personnes = service.Personnes(connection, id);
        if (!string.IsNullOrWhiteSpace(Acte.idlogement))
        {
            LogementLib = Db.Scalar<string>(connection,
                "SELECT nom FROM logement WHERE id = ?", Acte.idlogement);
            if (string.IsNullOrWhiteSpace(LogementLib)) LogementLib = Acte.idlogement;
        }
    }
}
