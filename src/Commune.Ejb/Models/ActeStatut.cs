using ApjCore.Bean;
using System.Data.Common;

namespace commune;

public sealed class ActeStatut : ClassMAPTable
{
    public string id { get; set; }
    public string idacte { get; set; }
    public string idtypeacte { get; set; }
    public string typelib { get; set; }
    public int nb { get; set; }

    public ActeStatut() { setNomTable("acte_statut"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    public static List<ActeStatut> PourCible(DbConnection connection, string idActe)
    {
        return Data.Db.Query<ActeStatut>(connection,
            "SELECT id, idacte, idtypeacte, typelib, nb FROM acte_statut WHERE idacte = ? ORDER BY typelib", idActe);
    }
}
