using System.Data.Common;
using ApjCore.Bean;
using ApjCore.Historique;

namespace user;

public static class UpdateObject
{
    public static object updateObject(ClassMAPTable entity, DbConnection connection, MapUtilisateur currentUser,
        UserEJBBean session)
    {
        if (entity is ClassEtat || entity is ClassUser)
            entity.setValChamp("iduser", currentUser.getTuppleID());

        entity.updateObject(currentUser.getTuppleID(), connection);
        return entity;
    }
}
