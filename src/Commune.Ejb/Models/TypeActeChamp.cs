using System.Data.Common;
using ApjCore.Bean;

namespace commune;

/// <summary>
/// TYPE_ACTE_CHAMP : champs spécifiques configurés pour un type d'acte.
/// Le serveur s'appuie sur ces lignes pour rendre, accepter ou effacer les
/// champs spécifiques du formulaire de saisie d'un acte.
/// </summary>
public sealed class TypeActeChamp : ClassMAPTable
{
    public static readonly string[] ChampsAutorises =
    {
        "dateevenement", "idlogement", "idacteprecedent", "idactecible", "designation"
    };

    public string id { get; set; }
    public string idtypeacte { get; set; }
    public string nomchamp { get; set; }
    public int obligatoire { get; set; }

    public TypeActeChamp() { setNomTable("type_acte_champ"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    public override void construirePK(DbConnection connection)
    {
        preparePk("TAC", "getseq_type_acte_champ");
        id = makePK(connection);
    }

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getIdtypeacte() => idtypeacte;
    public void setIdtypeacte(string value) => idtypeacte = value;
    public string getNomchamp() => nomchamp;
    public void setNomchamp(string value) => nomchamp = value?.Trim().ToLowerInvariant();
    public int getObligatoire() => obligatoire;
    public void setObligatoire(int value) => obligatoire = value;

    public bool EstObligatoire => obligatoire == 1;

    public override void controler(DbConnection connection)
    {
        Valider(connection, true);
    }

    public override void controlerUpdate(DbConnection connection)
    {
        if (Get(connection, id) == null)
            throw new InvalidOperationException("Champ de type d'acte introuvable.");
        Valider(connection, false);
    }

    public override int updateObject(string u, DbConnection c)
    {
        controlerUpdate(c);
        setMode("modif");
        return updateToTableWithHisto(u, c);
    }

    public override void controlerDelete(DbConnection connection)
    {
        if (Get(connection, id) == null)
            throw new InvalidOperationException("Champ de type d'acte introuvable.");
    }

    private void Valider(DbConnection connection, bool creation)
    {
        if (!creation && string.IsNullOrWhiteSpace(id))
            throw new InvalidOperationException("Le code du champ de type d'acte est obligatoire.");
        if (string.IsNullOrWhiteSpace(idtypeacte))
            throw new InvalidOperationException("Le type d'acte du champ est obligatoire.");
        idtypeacte = idtypeacte.Trim();
        if (TypeActe.Get(connection, idtypeacte) == null)
            throw new InvalidOperationException("Type d'acte inconnu.");
        nomchamp = nomchamp?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(nomchamp) || !ChampsAutorises.Contains(nomchamp, StringComparer.OrdinalIgnoreCase))
            throw new InvalidOperationException("Champ spécifique non autorisé : " + nomchamp + ".");
        if (obligatoire is not (0 or 1))
            throw new InvalidOperationException("L'indicateur obligatoire doit valoir 0 ou 1.");

        if (creation && !string.IsNullOrWhiteSpace(id)
            && Convert.ToInt32(Data.Db.Scalar(connection,
                "SELECT COUNT(*) FROM type_acte_champ WHERE id = ?", id) ?? 0) > 0)
            throw new InvalidOperationException("Un champ de type d'acte avec ce code existe déjà.");

        string sql = "SELECT COUNT(*) FROM type_acte_champ WHERE idtypeacte = ? AND nomchamp = ?";
        if (!creation) sql += " AND id <> ?";
        int doublons = Convert.ToInt32(creation
            ? Data.Db.Scalar(connection, sql, idtypeacte, nomchamp)
            : Data.Db.Scalar(connection, sql, idtypeacte, nomchamp, id) ?? 0);
        if (doublons > 0)
            throw new InvalidOperationException("Ce champ est déjà configuré pour ce type d'acte.");
    }

    public static List<TypeActeChamp> Liste(DbConnection connection)
    {
        return Data.Db.Query<TypeActeChamp>(connection, SqlSelect + " ORDER BY id");
    }

    public static List<TypeActeChamp> Liste(DbConnection connection, string idType)
    {
        if (string.IsNullOrWhiteSpace(idType)) return Liste(connection);
        return Data.Db.Query<TypeActeChamp>(connection,
            SqlSelect + " WHERE idtypeacte = ? ORDER BY id", idType);
    }

    public static List<TypeActeChamp> PourType(DbConnection connection, string idType)
    {
        if (string.IsNullOrWhiteSpace(idType)) return new List<TypeActeChamp>();
        return Liste(connection, idType);
    }

    public static TypeActeChamp Get(DbConnection connection, string id)
    {
        return Data.Db.QueryFirst<TypeActeChamp>(connection, SqlSelect + " WHERE id = ?", id);
    }

    public static TypeActeChamp GetParNom(DbConnection connection, string idType, string nomChamp)
    {
        if (string.IsNullOrWhiteSpace(idType) || string.IsNullOrWhiteSpace(nomChamp)) return null;
        return Data.Db.QueryFirst<TypeActeChamp>(connection,
            SqlSelect + " WHERE idtypeacte = ? AND nomchamp = ?", idType, nomChamp.Trim().ToLowerInvariant());
    }

    public static string Libelle(string nomChamp)
    {
        return (nomChamp ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "dateevenement" => "Date de l'événement",
            "idlogement" => "Logement",
            "idacteprecedent" => "Acte précédent",
            "idactecible" => "Acte cible",
            "designation" => "Désignation",
            _ => nomChamp
        };
    }

    private const string SqlSelect =
        "SELECT id, idtypeacte, nomchamp, obligatoire FROM type_acte_champ";
}
