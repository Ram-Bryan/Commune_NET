using System.Data.Common;
using ApjCore.Bean;

namespace commune;

public sealed class TypeActe : ClassMAPTable
{
    public string id { get; set; }
    public string nom { get; set; }
    public decimal prix { get; set; }
    public int? dureevalabilitemo { get; set; }
    public string operation { get; set; }
    public int nombrepersonnes { get; set; }
    public int lignesinitiales { get; set; }
    public int? ageminimum { get; set; }
    public int dateevenementobligatoire { get; set; }
    public int logementobligatoire { get; set; }
    public int designationobligatoire { get; set; }
    public int originalobligatoire { get; set; }
    public int copieobligatoire { get; set; }
    public int signataireobligatoire { get; set; }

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
    public string getOperation() => operation;
    public void setOperation(string value) => operation = value;
    public int getNombrepersonnes() => nombrepersonnes;
    public void setNombrepersonnes(int value) => nombrepersonnes = value;
    public int getLignesinitiales() => lignesinitiales;
    public void setLignesinitiales(int value) => lignesinitiales = value;
    public int? getAgeminimum() => ageminimum;
    public void setAgeminimum(int? value) => ageminimum = value;
    public int getDateevenementobligatoire() => dateevenementobligatoire;
    public void setDateevenementobligatoire(int value) => dateevenementobligatoire = value;
    public int getLogementobligatoire() => logementobligatoire;
    public void setLogementobligatoire(int value) => logementobligatoire = value;
    public int getDesignationobligatoire() => designationobligatoire;
    public void setDesignationobligatoire(int value) => designationobligatoire = value;
    public int getOriginalobligatoire() => originalobligatoire;
    public void setOriginalobligatoire(int value) => originalobligatoire = value;
    public int getCopieobligatoire() => copieobligatoire;
    public void setCopieobligatoire(int value) => copieobligatoire = value;
    public int getSignataireobligatoire() => signataireobligatoire;
    public void setSignataireobligatoire(int value) => signataireobligatoire = value;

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
        if (string.IsNullOrWhiteSpace(operation))
            throw new InvalidOperationException("L'opération métier du type d'acte est obligatoire.");
        string doublonOperationSql = "SELECT COUNT(*) FROM type_acte WHERE operation = ?";
        if (!creation) doublonOperationSql += " AND id <> ?";
        int doublonsOperation = Convert.ToInt32(creation
            ? Data.Db.Scalar(connection, doublonOperationSql, operation)
            : Data.Db.Scalar(connection, doublonOperationSql, operation, id) ?? 0);
        if (doublonsOperation > 0)
            throw new InvalidOperationException("Cette opération est déjà associée à un type d'acte.");
        if (nombrepersonnes < 0)
            throw new InvalidOperationException("Le nombre de personnes ne peut pas être négatif.");
        if (lignesinitiales < 1)
            throw new InvalidOperationException("Le nombre de lignes initiales doit être positif.");
        if (ageminimum.HasValue && ageminimum <= 0)
            throw new InvalidOperationException("L'âge minimum doit être strictement positif.");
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
        return Data.Db.Query<TypeActe>(connection, SqlSelect + " ORDER BY nom");
    }

    public static TypeActe Get(DbConnection connection, string id)
    {
        return Data.Db.QueryFirst<TypeActe>(connection, SqlSelect + " WHERE id = ?", id);
    }

    public static TypeActe GetOperation(DbConnection connection, string operation)
    {
        return Data.Db.QueryFirst<TypeActe>(connection, SqlSelect + " WHERE operation = ?", operation);
    }

    private const string SqlSelect =
        "SELECT id, nom, prix, dureevalabilitemo, operation, nombrepersonnes, lignesinitiales, ageminimum, " +
        "dateevenementobligatoire, logementobligatoire, designationobligatoire, originalobligatoire, " +
        "copieobligatoire, signataireobligatoire FROM type_acte";
}
