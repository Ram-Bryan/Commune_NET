using System.Data.Common;
using ApjCore.Bean;

namespace commune;

public sealed class TypeActe : ClassMAPTable
{
    public string id { get; set; }
    public string nom { get; set; }
    public decimal prix { get; set; }
    public int? dureevaliditemois { get; set; }
    public string operation { get; set; }
    public int personnesmin { get; set; }
    public int? personnesmax { get; set; }
    public int lignesinitiales { get; set; }
    public int? ageminimum { get; set; }
    public int dateevenementobligatoire { get; set; }
    public int logementobligatoire { get; set; }
    public int ciblepossible { get; set; }
    public int attestationobligatoire { get; set; }

    public TypeActe() { setNomTable("type_acte"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    /// <summary>Opération métier lue depuis le registre, jamais depuis une chaîne libre.</summary>
    public OperationActe Operation => ConstanteCommune.ParseOperation(operation);

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getNom() => nom;
    public void setNom(string value) => nom = value;
    public decimal getPrix() => prix;
    public void setPrix(decimal value) => prix = value;
    public int? getDureevaliditemois() => dureevaliditemois;
    public void setDureevaliditemois(int? value) => dureevaliditemois = value;
    public string getOperation() => operation;
    public void setOperation(string value) => operation = ConstanteCommune.Operation(ConstanteCommune.ParseOperation(value));
    public int getPersonnesmin() => personnesmin;
    public void setPersonnesmin(int value) => personnesmin = value;
    public int? getPersonnesmax() => personnesmax;
    public void setPersonnesmax(int? value) => personnesmax = value;
    public int getLignesinitiales() => lignesinitiales;
    public void setLignesinitiales(int value) => lignesinitiales = value;
    public int? getAgeminimum() => ageminimum;
    public void setAgeminimum(int? value) => ageminimum = value;
    public int getDateevenementobligatoire() => dateevenementobligatoire;
    public void setDateevenementobligatoire(int value) => dateevenementobligatoire = value;
    public int getLogementobligatoire() => logementobligatoire;
    public void setLogementobligatoire(int value) => logementobligatoire = value;
    public int getCiblepossible() => ciblepossible;
    public void setCiblepossible(int value) => ciblepossible = value;
    public int getAttestationobligatoire() => attestationobligatoire;
    public void setAttestationobligatoire(int value) => attestationobligatoire = value;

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
        operation = ConstanteCommune.Operation(ConstanteCommune.ParseOperation(operation));
        string doublonOperationSql = "SELECT COUNT(*) FROM type_acte WHERE operation = ?";
        if (!creation) doublonOperationSql += " AND id <> ?";
        int doublonsOperation = Convert.ToInt32(creation
            ? Data.Db.Scalar(connection, doublonOperationSql, operation)
            : Data.Db.Scalar(connection, doublonOperationSql, operation, id) ?? 0);
        if (doublonsOperation > 0)
            throw new InvalidOperationException("Cette opération est déjà associée à un type d'acte.");
        if (personnesmin < 1 || (personnesmax.HasValue && personnesmax < personnesmin))
            throw new InvalidOperationException("Les bornes du nombre de personnes sont invalides.");
        if (lignesinitiales < 1)
            throw new InvalidOperationException("Le nombre de lignes initiales doit être positif.");
        if (ageminimum.HasValue && ageminimum <= 0)
            throw new InvalidOperationException("L'âge minimum doit être strictement positif.");
        if (prix < 0)
            throw new InvalidOperationException("Le prix ne peut pas être négatif.");
        if (dureevaliditemois.HasValue && dureevaliditemois <= 0)
            throw new InvalidOperationException("La durée de validité doit être strictement positive.");
        if (new[] { dateevenementobligatoire, logementobligatoire, ciblepossible, attestationobligatoire }
            .Any(value => value is not (0 or 1)))
            throw new InvalidOperationException("Les indicateurs du type d'acte doivent valoir 0 ou 1.");

        OperationActe operationMetier = ConstanteCommune.ParseOperation(operation);
        if (ConstanteCommune.EstCible(operationMetier))
        {
            if (ciblepossible != 1)
                throw new InvalidOperationException(
                    "Une certification ou une légalisation exige ciblepossible = 1.");
        }
        else if (ciblepossible == 1)
        {
            throw new InvalidOperationException(
                "ciblepossible n'est permis que pour une certification ou une légalisation.");
        }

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

    public static void VerifierRegistre(DbConnection connection)
    {
        HashSet<OperationActe> presentes = new();
        foreach (TypeActe type in Liste(connection))
        {
            OperationActe operation = ConstanteCommune.ParseOperation(type.operation);
            if (!presentes.Add(operation))
                throw new InvalidOperationException("Plusieurs types utilisent l'opération " + operation + ".");
            if (ConstanteCommune.EstCible(operation) && type.ciblepossible != 1)
                throw new InvalidOperationException(
                    "TYPE_ACTE." + type.id + " : ciblepossible doit valoir 1 pour une certification ou une légalisation.");
            if (!ConstanteCommune.EstCible(operation) && type.ciblepossible == 1)
                throw new InvalidOperationException(
                    "TYPE_ACTE." + type.id + " : ciblepossible n'est permis que pour CERTIFICATION et LEGALISATION.");
        }

        OperationActe[] manquantes = Enum.GetValues<OperationActe>().Except(presentes).ToArray();
        if (manquantes.Length > 0)
            throw new InvalidOperationException("Opérations absentes de TYPE_ACTE : " + string.Join(", ", manquantes));
    }

    public static TypeActe Get(DbConnection connection, string id)
    {
        return Data.Db.QueryFirst<TypeActe>(connection, SqlSelect + " WHERE id = ?", id);
    }

    public static TypeActe GetOperation(DbConnection connection, string operation)
    {
        string code = ConstanteCommune.Operation(ConstanteCommune.ParseOperation(operation));
        return Data.Db.QueryFirst<TypeActe>(connection, SqlSelect + " WHERE operation = ?", code);
    }

    private const string SqlSelect =
        "SELECT id, nom, prix, dureevaliditemois, operation, personnesmin, personnesmax, lignesinitiales, ageminimum, " +
        "dateevenementobligatoire, logementobligatoire, ciblepossible, attestationobligatoire FROM type_acte";
}
