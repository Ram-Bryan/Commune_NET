using System.Data.Common;
using ApjCore.Bean;
using ApjCore.Historique;
using ApjCore.Utilitaire;

namespace utilisateur;

public sealed class ActionRole : ClassMAPTable
{
    public string id { get; set; }
    public string nomTableObjet { get; set; }
    public string action { get; set; }
    public int roleminimum { get; set; }
    public string direction { get; set; }
    public string utilisateur { get; set; }
    public string groupeTable { get; set; }

    public ActionRole()
    {
        setNomTable("ACTIONROLE");
    }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    public override void construirePK(DbConnection connection)
    {
        preparePk("ACT", "getSeqactionrole");
        id = makePK(connection);
    }

    public string getId() => id;
    public void setId(string value) => id = value;
    public string getNomTableObjet() => nomTableObjet;
    public void setNomTableObjet(string value) => nomTableObjet = value;
    public string getAction() => action;
    public void setAction(string value) => action = value;
    public int getRoleminimum() => roleminimum;
    public void setRoleminimum(int value) => roleminimum = value;
    public string getDirection() => direction;
    public void setDirection(string value) => direction = value;
    public string getUtilisateur() => utilisateur;
    public void setUtilisateur(string value) => utilisateur = value;
    public new string getGroupeTable() => groupeTable;
    public void setGroupeTable(string value) => groupeTable = value;

    public bool estAutorise(MapUtilisateur user, string requestedAction, ClassMAPTable entity)
    {
        if (user == null || entity == null) return false;

        bool directionAutorisee = string.IsNullOrWhiteSpace(direction)
            || "%".Equals(direction, StringComparison.OrdinalIgnoreCase);
        if (!directionAutorisee)
        {
            directionAutorisee = direction.Split(';', StringSplitOptions.RemoveEmptyEntries)
                .Any(value => string.Equals(user.getAdruser(), value.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrEmpty(groupeTable) && !entity.estDansleGroupeTable(groupeTable)) return false;
        if (!string.IsNullOrEmpty(nomTableObjet)
            && !string.Equals(nomTableObjet, entity.getNomTable(), StringComparison.OrdinalIgnoreCase)) return false;
        if (roleminimum > user.getRang()) return false;
        if (!string.IsNullOrEmpty(action)
            && !string.Equals(action, requestedAction, StringComparison.OrdinalIgnoreCase)) return false;
        return directionAutorisee;
    }

    public static bool estAutorise(ActionRole[] roles, MapUtilisateur user, string requestedAction, ClassMAPTable entity)
    {
        if (entity == null || user == null) return false;
        if ("HISTORIQUE".Equals(entity.getNomTable(), StringComparison.OrdinalIgnoreCase)
            || user.getRang() >= ConstanteUser.getRangDG()) return true;
        if (roles == null || roles.Length == 0) return true;
        return roles.Any(role => role != null && role.estAutorise(user, requestedAction, entity));
    }

    public static bool estAutorise(string requestedAction, ClassMAPTable entity) => true;
}
