using System.Data.Common;
using ApjCore.Bean;

namespace commune;

public sealed class Commune : ClassMAPTable
{
    public string id { get; set; }
    public string nom { get; set; }

    public Commune() { setNomTable("commune"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    public override void construirePK(DbConnection connection)
    {
        preparePk("COM", "getseq_commune");
        id = makePK(connection);
    }

    public override void controler(DbConnection connection)
    {
        Valider();
    }

    public override void controlerUpdate(DbConnection connection)
    {
        if (GetBrut(connection, id) == null)
            throw new InvalidOperationException("Commune introuvable.");
        Valider();
    }

    public override int updateObject(string u, DbConnection c)
    {
        controlerUpdate(c);
        setMode("modif");
        return updateToTableWithHisto(u, c);
    }

    private void Valider()
    {
        id = string.IsNullOrWhiteSpace(id) ? null : id.Trim();
        nom = nom?.Trim();
        if (string.IsNullOrWhiteSpace(nom))
            throw new InvalidOperationException("Le nom de la commune est obligatoire.");
    }

    private static Commune GetBrut(DbConnection connection, string id)
    {
        return Data.Db.QueryFirst<Commune>(connection,
            "SELECT id, nom FROM commune WHERE id = ?", id);
    }

    public override void controlerDelete(DbConnection connection)
    {
        int references = Convert.ToInt32(Data.Db.Scalar(connection,
            "SELECT COUNT(*) FROM fokontany WHERE idcommune = ?", id) ?? 0);
        if (references > 0)
            throw new InvalidOperationException("Suppression impossible : la commune contient des fokontany.");
        int actes = Convert.ToInt32(Data.Db.Scalar(connection,
            "SELECT COUNT(*) FROM acte WHERE idcommune = ?", id) ?? 0);
        if (actes > 0)
            throw new InvalidOperationException("Suppression impossible : la commune est référencée par un acte.");
    }

    public override string[] getMotCles() => new[] { "nom" };
    public override string[] getValMotCles() => new[] { "nom" };

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getNom() => nom;
    public void setNom(string value) => nom = value;

    public static List<CommuneLib> Liste(DbConnection connection)
    {
        return Data.Db.Query<CommuneLib>(connection, "SELECT id, nom FROM commune_lib ORDER BY nom");
    }
}
