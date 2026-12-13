using System.Data.Common;
using ApjCore.Bean;

namespace commune;

public sealed class TypeActe : ClassMAPTable
{
    public string id { get; set; }
    public string nom { get; set; }
    public decimal prix { get; set; }
    public int? dureevalabilitemo { get; set; }

    public TypeActe() { setNomTable("type_acte"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getNom() => nom;
    public void setNom(string value) => nom = value;
    public decimal getPrix() => prix;
    public void setPrix(decimal value) => prix = value;
    public int? getDureevalabilitemo() => dureevalabilitemo;
    public void setDureevalabilitemo(int? value) => dureevalabilitemo = value;

    public override void controler(DbConnection connection)
    {
        Valider(connection, true);
    }

    public override void controlerUpdate(DbConnection connection)
    {
        if (Get(connection, id) == null)
            throw new InvalidOperationException("Type d'acte introuvable.");
        Valider(connection, false);
    }

    public override void controlerDelete(DbConnection connection)
    {
        if (Convert.ToInt32(Data.Db.Scalar(connection, "SELECT COUNT(*) FROM acte WHERE idtypeacte = ?", id) ?? 0) > 0)
            throw new InvalidOperationException("Suppression impossible : des actes utilisent ce type.");
        if (Convert.ToInt32(Data.Db.Scalar(connection,
            "SELECT COUNT(*) FROM type_acte_necessaire WHERE idtypemere = ? OR idtyperequis = ?", id, id) ?? 0) > 0)
            throw new InvalidOperationException("Suppression impossible : ce type est référencé par un document requis.");
    }

    private void Valider(DbConnection connection, bool creation)
    {
        if (string.IsNullOrWhiteSpace(id) || id.Length > 30)
            throw new InvalidOperationException("Le code du type d'acte est obligatoire (30 caractères maximum).");
        if (string.IsNullOrWhiteSpace(nom))
            throw new InvalidOperationException("Le nom du type d'acte est obligatoire.");
        if (prix < 0)
            throw new InvalidOperationException("Le prix ne peut pas être négatif.");
        if (dureevalabilitemo.HasValue && dureevalabilitemo <= 0)
            throw new InvalidOperationException("La durée de validité doit être strictement positive.");

        string sql = "SELECT COUNT(*) FROM type_acte WHERE id = ?";
        if (!creation) sql += " AND id <> ?";
        int doublons = Convert.ToInt32(creation
            ? Data.Db.Scalar(connection, sql, id)
            : Data.Db.Scalar(connection, sql, id, id) ?? 0);
        if (doublons > 0)
            throw new InvalidOperationException("Un type d'acte avec ce code existe déjà.");
    }

    public static List<TypeActe> Liste(DbConnection connection)
    {
        return Data.Db.Query<TypeActe>(connection,
            "SELECT id, nom, prix, dureevalabilitemo FROM type_acte ORDER BY nom");
    }

    public static TypeActe Get(DbConnection connection, string id)
    {
        return Data.Db.QueryFirst<TypeActe>(connection,
            "SELECT id, nom, prix, dureevalabilitemo FROM type_acte WHERE id = ?", id);
    }
}
