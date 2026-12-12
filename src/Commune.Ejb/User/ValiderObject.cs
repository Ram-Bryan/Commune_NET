using System.Data.Common;
using ApjCore.Bean;
using ApjCore.Constante;
using ApjCore.Historique;

namespace user;

public static class ValiderObject
{
    public static object validerObject(DbConnection connection, ClassMAPTable entity, UserEJBBean session,
        MapUtilisateur currentUser, object[] listeConfig)
    {
        entity.setMode("modif");
        if (!utilisateur.ActionRole.estAutorise("valider", entity))
            throw new InvalidOperationException("Vous n'êtes pas autorisé à valider.");

        ClassMAPTable stored = entity.getById(entity.getTuppleID(), null, connection);
        if (stored == null)
            throw new InvalidOperationException("Objet inexistant dans " + entity.getNomTable());

        stored.setMode("modif");
        if (stored is ClassEtat state)
        {
            if (state.getEtat() >= ConstanteEtat.getEtatValider())
                throw new InvalidOperationException("Objet déjà visé");
            state.validerObject(currentUser.getTuppleID(), connection);
            return state;
        }

        stored.controler(connection);
        stored.setValChamp("etat", ConstanteEtat.getEtatValider());
        stored.updateToTableWithHisto(currentUser.getTuppleID(), connection);
        return stored;
    }
}
