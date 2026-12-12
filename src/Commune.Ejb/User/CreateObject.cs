using System.Data.Common;
using ApjCore.Bean;
using ApjCore.Historique;

namespace user;

public static class CreateObject
{
    public static object createObject(ClassMAPTable entity, DbConnection connection, MapUtilisateur currentUser,
        UserEJBBean session, object[] listeConfig, ClassMAPTable[] listeSource)
    {
        string actingUser = currentUser.getTuppleID();
        if (!string.IsNullOrEmpty(actingUser) && actingUser.Contains('/'))
            actingUser = actingUser.Split('/')[0];

        if (entity is ClassEtat)
        {
            entity.setValChamp("etat", 1);
            entity.setValChamp("iduser", actingUser);
        }
        if (entity is ClassUser)
            entity.setValChamp("iduser", actingUser);

        return entity.createObject(currentUser.getTuppleID(), connection);
    }
}
