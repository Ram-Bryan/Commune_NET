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
    public int? ageminimum { get; set; }
    public int ciblepossible { get; set; }

    public TypeActe() { setNomTable("type_acte"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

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
    public int? getAgeminimum() => ageminimum;
    public void setAgeminimum(int? value) => ageminimum = value;
    public int getCiblepossible() => ciblepossible;
    public void setCiblepossible(int value) => ciblepossible = value;

    public List<TypeActeChamp> Champs(DbConnection connection) => TypeActeChamp.PourType(connection, id);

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

    public override int updateObject(string u, DbConnection c)
    {
        controlerUpdate(c);
        setMode("modif");
        return updateToTableWithHisto(u, c);
    }

    public override void controlerDelete(DbConnection connection)
    {
        if (Convert.ToInt32(Data.Db.Scalar(connection, "SELECT COUNT(*) FROM acte WHERE idtypeacte = ?", id) ?? 0) > 0)
            throw new InvalidOperationException("Suppression impossible : des actes utilisent ce type.");
        if (Convert.ToInt32(Data.Db.Scalar(connection,
            "SELECT COUNT(*) FROM type_acte_champ WHERE idtypeacte = ?", id) ?? 0) > 0)
            throw new InvalidOperationException("Suppression impossible : des champs spécifiques sont configurés pour ce type.");
        if (Convert.ToInt32(Data.Db.Scalar(connection,
            "SELECT COUNT(*) FROM type_acte_necessaire WHERE idtypemere = ? OR idtyperequis = ?", id, id) ?? 0) > 0)
            throw new InvalidOperationException("Suppression impossible : ce type est référencé par un document requis.");
    }

    private void Valider(DbConnection connection, bool creation)
    {
        if (creation) id = id?.Trim().ToUpperInvariant();
        else id = id?.Trim();
        if (string.IsNullOrWhiteSpace(id) || id.Length > 30)
            throw new InvalidOperationException("Le code du type d'acte est obligatoire (30 caractères maximum).");
        if (id.Any(caractere => !((caractere >= 'A' && caractere <= 'Z')
            || (caractere >= '0' && caractere <= '9') || caractere == '_')))
            throw new InvalidOperationException("Le code du type d'acte ne peut contenir que des lettres, des chiffres et des tirets bas.");
        nom = nom?.Trim();
        if (string.IsNullOrWhiteSpace(nom))
            throw new InvalidOperationException("Le nom du type d'acte est obligatoire.");
        if (string.IsNullOrWhiteSpace(operation))
            throw new InvalidOperationException("L'opération métier du type d'acte est obligatoire.");
        operation = ConstanteCommune.Operation(ConstanteCommune.ParseOperation(operation));
        if (personnesmin < 1 || (personnesmax.HasValue && personnesmax < personnesmin))
            throw new InvalidOperationException("Les bornes du nombre de personnes sont invalides.");
        if (ageminimum.HasValue && ageminimum <= 0)
            throw new InvalidOperationException("L'âge minimum doit être strictement positif.");
        if (prix < 0)
            throw new InvalidOperationException("Le prix ne peut pas être négatif.");
        if (dureevaliditemois.HasValue && dureevaliditemois <= 0)
            throw new InvalidOperationException("La durée de validité doit être strictement positive.");
        if (ciblepossible is not (0 or 1))
            throw new InvalidOperationException("Les indicateurs du type d'acte doivent valoir 0 ou 1.");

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
            // Plusieurs types peuvent partager la même opération métier.
            presentes.Add(ConstanteCommune.ParseOperation(type.operation));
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
        // Plusieurs types peuvent partager une opération. On privilégie le code
        // stable historique (ex. NAISSANCE) puis l'ordre alphabétique pour un
        // choix déterministe (ex. création automatique de l'acte de naissance).
        return Data.Db.QueryFirst<TypeActe>(connection,
            SqlSelect + " WHERE operation = ? ORDER BY CASE WHEN id = ? THEN 0 ELSE 1 END, id",
            code, code);
    }

    private const string SqlSelect =
        "SELECT id, nom, prix, dureevaliditemois, operation, personnesmin, personnesmax, ageminimum, ciblepossible " +
        "FROM type_acte";
}
