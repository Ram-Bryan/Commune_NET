using System.Data.Common;
using System.Globalization;
using ApjCore.Bean;

namespace commune;

public sealed class ActeStatut : ClassMAPTable
{
    public string id { get; set; }
    public string idacte { get; set; }
    public string idtypeacte { get; set; }
    public string typelib { get; set; }
    public int nb { get; set; }
    /// <summary>Opération du type, lue dans TYPE_ACTE (jamais déduite du code).</summary>
    public string operation { get; set; }

    public ActeStatut() { setNomTable("acte_statut"); }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    /// <summary>Libellé de fiche : « Certifié ×2 », « Légalisé ×1 », ...</summary>
    public string getLibelle()
    {
        string code = string.IsNullOrWhiteSpace(operation) ? idtypeacte : operation;
        OperationActe operationMetier = ConstanteCommune.ParseOperation(code);
        string verbe = ConstanteCommune.EstCible(operationMetier)
            ? ConstanteCommune.LibelleStatut(operationMetier)
            : (string.IsNullOrWhiteSpace(typelib) ? idtypeacte : typelib);
        return verbe + " ×" + nb.ToString(CultureInfo.InvariantCulture);
    }

    public static List<ActeStatut> PourCible(DbConnection connection, string idActe)
    {
        return Data.Db.Query<ActeStatut>(connection,
            "SELECT s.id, s.idacte, s.idtypeacte, s.typelib, s.nb, t.operation " +
            "FROM acte_statut s JOIN type_acte t ON t.id = s.idtypeacte " +
            "WHERE s.idacte = ? ORDER BY s.typelib", idActe);
    }
}
