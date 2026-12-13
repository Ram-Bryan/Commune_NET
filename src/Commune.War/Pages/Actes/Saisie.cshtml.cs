using System.Data.Common;
using System.Security.Claims;
using ApjCore.Utilitaire;
using commune.Data;
using commune.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ActeEntity = commune.Acte;
using PersonneEntity = commune.Personne;

namespace Commune.War.Pages.Actes;

public sealed class SaisieModel : PageModel
{
    [BindProperty]
    public string Id { get; set; }

    [BindProperty]
    public string Idtypeacte { get; set; }

    [BindProperty]
    public string Idcommune { get; set; }

    [BindProperty]
    public string Iddemandeur { get; set; }

    [BindProperty]
    public DateTime? Dateacte { get; set; }

    [BindProperty]
    public DateTime? Dateevenement { get; set; }

    [BindProperty]
    public decimal? Montant { get; set; }

    [BindProperty]
    public string Idlogement { get; set; }

    [BindProperty]
    public DateTime? Dateexpiration { get; set; }

    [BindProperty]
    public string Idacteprecedent { get; set; }

    [BindProperty]
    public string Designation { get; set; }

    [BindProperty]
    public int? OriginalPresente { get; set; }

    [BindProperty]
    public int? CopiePresentee { get; set; }

    [BindProperty]
    public int? SignatairePresent { get; set; }

    [BindProperty]
    public List<string> PersonneIds { get; set; } = new();

    [BindProperty]
    public string NouveauNom { get; set; }

    [BindProperty]
    public string NouveauPrenom { get; set; }

    [BindProperty]
    public string NouveauSexe { get; set; }

    [BindProperty]
    public DateTime? NouvelleNaissance { get; set; }

    public bool EstModification => !string.IsNullOrWhiteSpace(Id);
    public string Erreur { get; set; }
    public List<commune.TypeActe> Types { get; private set; } = new();
    public List<commune.CommuneLib> Communes { get; private set; } = new();
    public List<commune.PersonneLib> Personnes { get; private set; } = new();
    public List<commune.LogementLib> Logements { get; private set; } = new();
    public List<commune.Sexe> Sexes { get; private set; } = new();
    public Dictionary<string, string> Proches { get; private set; } = new();

    public void OnGet(string id = null, string type = null)
    {
        LoadReferences();

        if (string.IsNullOrWhiteSpace(id))
        {
            Dateacte = DateTime.Today;
            if (!string.IsNullOrWhiteSpace(type)) Idtypeacte = type;
            return;
        }

        using DbConnection connection = new UtilDB().GetConn();
        ActeService service = new();
        ActeEntity acte = service.GetBrut(connection, id);
        if (acte == null)
        {
            Erreur = "Acte introuvable.";
            return;
        }
        Id = acte.id;
        Idtypeacte = acte.idtypeacte;
        Idcommune = acte.idcommune;
        Iddemandeur = acte.iddemandeur;
        Dateacte = acte.dateacte;
        Dateevenement = acte.dateevenement;
        Montant = acte.montant;
        Idlogement = acte.idlogement;
        Dateexpiration = acte.dateexpiration;
        Idacteprecedent = acte.idacteprecedent;
        Designation = acte.designation;
        OriginalPresente = acte.originalpresente;
        CopiePresentee = acte.copiepresentee;
        SignatairePresent = acte.signatairepresent;
        PersonneIds = service.PersonneIds(connection, id);
    }

    public IActionResult OnPost()
    {
        LoadReferences();

        if (string.IsNullOrWhiteSpace(Idtypeacte))
        {
            Erreur = "Le type d'acte est obligatoire.";
            return Page();
        }
        if (string.IsNullOrWhiteSpace(Idcommune))
        {
            Erreur = "La commune qui délivre l'acte est obligatoire.";
            return Page();
        }
        if (string.IsNullOrWhiteSpace(Iddemandeur) && string.IsNullOrWhiteSpace(NouveauNom))
        {
            Erreur = "Le demandeur est obligatoire (ou créez-en un rapidement).";
            return Page();
        }
        if (!string.IsNullOrWhiteSpace(NouveauNom) && (string.IsNullOrWhiteSpace(NouveauSexe) || !NouvelleNaissance.HasValue))
        {
            Erreur = "Pour créer rapidement le demandeur, renseignez son sexe et sa date de naissance.";
            return Page();
        }

        string user = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0";
        using DbConnection connection = Db.Open(out UtilDB database, true);
        try
        {
            if (!string.IsNullOrWhiteSpace(NouveauNom))
            {
                PersonneEntity demandeur = new()
                {
                    nom = NouveauNom.Trim(),
                    prenom = NouveauPrenom?.Trim(),
                    idsexe = NouveauSexe,
                    datenaissance = NouvelleNaissance,
                    lieunaissance = null,
                    idpere = null,
                    idmere = null
                };
                new PersonneService().Create(connection, demandeur, user, null, null);
                Iddemandeur = demandeur.id;
            }

            ActeEntity acte = new()
            {
                id = string.IsNullOrWhiteSpace(Id) ? null : Id,
                idtypeacte = Idtypeacte,
                idcommune = Idcommune,
                iddemandeur = Iddemandeur,
                dateacte = Dateacte,
                dateevenement = Dateevenement,
                montant = Montant ?? -1m
            };

            bool avecLogement = EstType(commune.ConstanteCommune.TypeNaissance) || EstType(commune.ConstanteCommune.TypeDemenagement);
            acte.idlogement = avecLogement && !string.IsNullOrWhiteSpace(Idlogement) ? Idlogement : null;

            bool avecDocument = EstType(commune.ConstanteCommune.TypeCertification) || EstType(commune.ConstanteCommune.TypeLegalisation);
            acte.designation = avecDocument ? NullSiVide(Designation) : null;
            acte.originalpresente = EstType(commune.ConstanteCommune.TypeCertification) ? OriginalPresente : null;
            acte.copiepresentee = EstType(commune.ConstanteCommune.TypeCertification) ? CopiePresentee : null;
            acte.signatairepresent = EstType(commune.ConstanteCommune.TypeLegalisation) ? SignatairePresent : null;

            bool estCin = EstType(commune.ConstanteCommune.TypeCin);
            acte.idacteprecedent = estCin ? NullSiVide(Idacteprecedent) : null;
            acte.dateexpiration = estCin ? Dateexpiration : null;

            ActeService service = new();
            if (EstModification)
            {
                service.Update(connection, acte, PersonneIds, user);
                database.valider();
                TempData["Message"] = "Acte modifié.";
            }
            else
            {
                service.Create(connection, acte, PersonneIds, user, acte.idlogement);
                database.valider();
                TempData["Message"] = "Acte enregistré à l'état créé. Il peut maintenant être visé.";
            }
            return RedirectToPage("Fiche", new { id = acte.id });
        }
        catch (Exception ex)
        {
            database.annuler();
            Erreur = ex.Message;
            return Page();
        }
    }

    private bool EstType(string type) => string.Equals(Idtypeacte, type, StringComparison.OrdinalIgnoreCase);

    private static string NullSiVide(string valeur) => string.IsNullOrWhiteSpace(valeur) ? null : valeur.Trim();

    private void LoadReferences()
    {
        using DbConnection connection = new UtilDB().GetConn();
        ReferenceService references = new();
        Types = references.TypesActe(connection);
        Communes = references.Communes(connection);
        Personnes = new PersonneService().Liste(connection, null, null, null, null);
        Logements = references.Logements(connection);
        Sexes = references.Sexes(connection);
        Proches = ChargerProches(connection);
    }

    private Dictionary<string, string> ChargerProches(DbConnection connection)
    {
        Dictionary<string, string> proches = new(StringComparer.OrdinalIgnoreCase);
        Dictionary<string, string> logementParPersonne = Db.Query<LienRow>(connection,
                "SELECT idpersonne AS id, idlogement FROM residence_actuelle")
            .Where(l => !string.IsNullOrWhiteSpace(l.idlogement))
            .GroupBy(l => l.id, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().idlogement, StringComparer.OrdinalIgnoreCase);
        List<commune.Mariage> mariages = Db.Query<commune.Mariage>(connection,
            "SELECT id, idconjoint1, idconjoint2, datedebut, idactedebut, idactefin FROM mariage WHERE idactefin IS NULL");
        List<commune.Personne> filiations = Db.Query<commune.Personne>(connection,
            "SELECT id, idpere, idmere FROM personne WHERE idpere IS NOT NULL OR idmere IS NOT NULL");

        foreach (commune.PersonneLib personne in Personnes)
        {
            if (!logementParPersonne.TryGetValue(personne.id, out string logement)) continue;
            HashSet<string> famille = new(StringComparer.OrdinalIgnoreCase);
            foreach (commune.Mariage mariage in mariages)
            {
                if (string.Equals(mariage.idconjoint1, personne.id, StringComparison.OrdinalIgnoreCase))
                    famille.Add(mariage.idconjoint2);
                else if (string.Equals(mariage.idconjoint2, personne.id, StringComparison.OrdinalIgnoreCase))
                    famille.Add(mariage.idconjoint1);
            }
            foreach (commune.Personne enfant in filiations)
            {
                if (string.Equals(enfant.idpere, personne.id, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(enfant.idmere, personne.id, StringComparison.OrdinalIgnoreCase))
                {
                    famille.Add(enfant.id);
                }
            }
            List<string> retenus = famille
                .Where(id => !string.IsNullOrWhiteSpace(id)
                    && !string.Equals(id, personne.id, StringComparison.OrdinalIgnoreCase)
                    && logementParPersonne.TryGetValue(id, out string autre) && autre == logement)
                .ToList();
            if (retenus.Count > 0) proches[personne.id] = string.Join(",", retenus);
        }
        return proches;
    }

    private sealed class LienRow
    {
        public string id { get; set; }
        public string idlogement { get; set; }
    }
}
