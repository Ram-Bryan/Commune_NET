using System.Data.Common;
using System.Security.Claims;
using ApjCore.Bean;
using ApjCore.Constante;
using ApjCore.Exceptions;
using ApjCore.Historique;
using ApjCore.Utilitaire;
using utilisateur;

namespace user;

public sealed class UserEJBBean : UserEJB
{
    private MapUtilisateur currentUser;
    private ActionRole[] actionRoles;
    private ValidationException validation;

    public UserEJBBean() : this(CreateDefaultUser()) { }

    public UserEJBBean(MapUtilisateur user, ActionRole[] roles = null)
    {
        currentUser = user ?? CreateDefaultUser();
        actionRoles = roles;
    }

    public static UserEJBBean fromClaims(ClaimsPrincipal principal, DbConnection connection)
    {
        if (!int.TryParse(principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int refuser))
            throw new UnauthorizedAccessException("Session utilisateur invalide.");

        MapUtilisateur user = new();
        user.setRefuser(refuser);
        user.setLoginuser(principal.Identity?.Name);
        user.setNomuser(principal.FindFirst("nomuser")?.Value);
        user.setAdruser(principal.FindFirst("adruser")?.Value);
        user.setIdrole(principal.FindFirst("idrole")?.Value);
        int.TryParse(principal.FindFirst("rang")?.Value, out int rank);
        user.setRang(rank);
        return new UserEJBBean(user, loadActionRoles(user, connection));
    }

    public MapUtilisateur getUser() => currentUser;
    public ActionRole[] getActionRole() => actionRoles;
    public void setActionRole(ActionRole[] actionRoles) => this.actionRoles = actionRoles;
    public ValidationException getValidation() => validation;
    public void setValidation(ValidationException value) => validation = value;

    public void testLogin(string user, string pass, string interim, string service)
    {
        UtilDB database = new();
        using DbConnection connection = database.GetConn();
        if (connection == null) throw new InvalidOperationException("Connexion Oracle indisponible.");
        database.commitOFF();
        try
        {
            testLogin(user, pass, interim, service, connection);
            database.valider();
        }
        catch
        {
            database.annuler();
            throw;
        }
    }

    public void testLogin(string user, string pass, string interim, string service, DbConnection connection)
    {
        MapUtilisateur authenticatedUser = new UtilisateurUtil().testLogin(user, pass, connection);
        currentUser = authenticatedUser;
        actionRoles = loadActionRoles(authenticatedUser, connection);

        MapHistorique loginHistory = new(
            null,
            DateTime.Today,
            Utilitaire.heureCourante(),
            "user.UserEJBBean",
            "login",
            authenticatedUser.getTuppleID(),
            authenticatedUser.getTuppleID());
        loginHistory.insertToTable(connection);
    }

    private static ActionRole[] loadActionRoles(MapUtilisateur user, DbConnection connection)
    {
        List<ActionRole> roles = new();
        using DbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT ID, NOMTABLEOBJET, ACTION, ROLEMINIMUM, DIRECTION, UTILISATEUR, GROUPETABLE "
            + "FROM ACTIONROLE WHERE UTILISATEUR = :refuser "
            + "OR (DIRECTION = :direction AND UTILISATEUR IS NULL) "
            + "OR (ROLEMINIMUM <= :rang AND UTILISATEUR IS NULL AND DIRECTION IS NULL)";

        DbParameter userIdParameter = command.CreateParameter();
        userIdParameter.ParameterName = "refuser";
        userIdParameter.Value = user.getTuppleID();
        command.Parameters.Add(userIdParameter);

        DbParameter directionParameter = command.CreateParameter();
        directionParameter.ParameterName = "direction";
        directionParameter.Value = string.IsNullOrEmpty(user.adruser) ? DBNull.Value : user.adruser;
        command.Parameters.Add(directionParameter);

        DbParameter rankParameter = command.CreateParameter();
        rankParameter.ParameterName = "rang";
        rankParameter.Value = user.getRang();
        command.Parameters.Add(rankParameter);

        using DbDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            roles.Add(new ActionRole
            {
                id = Convert.ToString(reader["ID"]),
                nomTableObjet = Convert.ToString(reader["NOMTABLEOBJET"]),
                action = Convert.ToString(reader["ACTION"]),
                roleminimum = Convert.ToInt32(reader["ROLEMINIMUM"] == DBNull.Value ? 0 : reader["ROLEMINIMUM"]),
                direction = Convert.ToString(reader["DIRECTION"]),
                utilisateur = Convert.ToString(reader["UTILISATEUR"]),
                groupeTable = Convert.ToString(reader["GROUPETABLE"])
            });
        }
        return roles.ToArray();
    }

    public object[] getData(ClassMAPTable entity, string query, DbConnection connection)
    {
        return CGenUtil.rechercher(entity, query, connection);
    }

    public object createObject(ClassMAPTable entity)
    {
        UtilDB database = new UtilDB();
        using DbConnection connection = database.GetConn();
        if (connection == null) throw new InvalidOperationException("Connexion Oracle indisponible.");
        database.commitOFF();
        try
        {
            object result = createObject(entity, connection);
            database.valider();
            return result;
        }
        catch
        {
            database.annuler();
            throw;
        }
    }

    public object createObject(ClassMAPTable entity, DbConnection connection)
    {
        EnsureAuthorized("insert", entity);
        if (currentUser.getRang() < 1) throw new InvalidOperationException("ERREUR DE DROIT");
        if (string.Equals(entity.getMode(), "annul", StringComparison.OrdinalIgnoreCase))
        {
            entity.setMode("annul");
            CreateObject.createObject(entity, connection, currentUser, this, null, null);
            return ValiderObject.validerObject(connection, entity, this, currentUser, null);
        }
        entity.setMode("modif");
        return CreateObject.createObject(entity, connection, currentUser, this, null, null);
    }

    public object updateObject(ClassMAPTable entity)
    {
        UtilDB database = new UtilDB();
        using DbConnection connection = database.GetConn();
        if (connection == null) throw new InvalidOperationException("Connexion Oracle indisponible.");
        database.commitOFF();
        try
        {
            object result = updateObject(entity, connection);
            database.valider();
            return result;
        }
        catch
        {
            database.annuler();
            throw;
        }
    }

    public object updateObject(ClassMAPTable entity, DbConnection connection)
    {
        EnsureAuthorized("update", entity);
        return UpdateObject.updateObject(entity, connection, currentUser, this);
    }

    public object updateObjectSimple(ClassMAPTable entity) => updateObject(entity);

    public object updateObjectSimple(ClassMAPTable entity, DbConnection connection)
    {
        EnsureAuthorized("update", entity);
        return UpdateObject.updateObject(entity, connection, currentUser, this);
    }

    public object validerObject(ClassMAPTable entity)
    {
        UtilDB database = new UtilDB();
        using DbConnection connection = database.GetConn();
        if (connection == null) throw new InvalidOperationException("Connexion Oracle indisponible.");
        database.commitOFF();
        try
        {
            object result = validerObject(entity, connection);
            database.valider();
            return result;
        }
        catch
        {
            database.annuler();
            throw;
        }
    }

    public object validerObject(ClassMAPTable entity, DbConnection connection)
    {
        EnsureAuthorized("validate", entity);
        return ValiderObject.validerObject(connection, entity, this, currentUser, null);
    }

    public object rejeterObject(ClassMAPTable entity, ClassMAPTable mother)
    {
        if (entity is not ClassEtat state) throw new InvalidOperationException("L'entité n'est pas une ClassEtat.");
        changeState(entity, "rejeter");
        return state;
    }

    public object cloturerObject(ClassMAPTable entity) => ChangeStateWithOwnConnection(entity,
        (state, connection) =>
        {
            if (currentUser.getRang() < 6) throw new InvalidOperationException("ERREUR DE DROIT");
            state.controlerCloture(connection);
            return state.cloturerObject(currentUser.getTuppleID(), connection);
        });

    public object cloturerObject(ClassMAPTable entity, DbConnection connection)
    {
        if (entity is not ClassEtat state) throw new InvalidOperationException("L'entité n'est pas une ClassEtat.");
        if (currentUser.getRang() < 6) throw new InvalidOperationException("ERREUR DE DROIT");
        state.controlerCloture(connection);
        return state.cloturerObject(currentUser.getTuppleID(), connection);
    }

    public object payerObject(ClassMAPTable entity) => ChangeStateWithOwnConnection(entity,
        (state, connection) =>
        {
            if (currentUser.getRang() < 6) throw new InvalidOperationException("ERREUR DE DROIT");
            state.controler(connection);
            return state.payerObject(currentUser.getTuppleID(), connection);
        });

    public object payerObject(ClassMAPTable entity, DbConnection connection)
    {
        if (entity is not ClassEtat state) throw new InvalidOperationException("L'entité n'est pas une ClassEtat.");
        if (currentUser.getRang() < 6) throw new InvalidOperationException("ERREUR DE DROIT");
        state.controler(connection);
        return state.payerObject(currentUser.getTuppleID(), connection);
    }

    public object annulerObject(ClassMAPTable entity) => ChangeStateWithOwnConnection(entity, (state, connection) => state.annulerObject(currentUser.getTuppleID(), connection));

    public object annulerObject(ClassMAPTable entity, DbConnection connection)
    {
        if (entity is not ClassEtat state) throw new InvalidOperationException("L'entité n'est pas une ClassEtat.");
        state.annulerObject(currentUser.getTuppleID(), connection);
        return state;
    }

    public object finaliser(ClassMAPTable entity)
    {
        return ChangeStateWithOwnConnection(entity, (state, connection) => state.finaliserObject(currentUser.getTuppleID(), connection));
    }

    public object finaliser(ClassMAPTable entity, DbConnection connection)
    {
        if (entity is not ClassEtat state) throw new InvalidOperationException("L'entité n'est pas une ClassEtat.");
        return state.finaliserObject(currentUser.getTuppleID(), connection);
    }

    public void deleteObject(ClassMAPTable entity)
    {
        UtilDB database = new UtilDB();
        using DbConnection connection = database.GetConn();
        if (connection == null) throw new InvalidOperationException("Connexion Oracle indisponible.");
        database.commitOFF();
        try
        {
            deleteObject(entity, connection);
            database.valider();
        }
        catch
        {
            database.annuler();
            throw;
        }
    }

    public void deleteObject(ClassMAPTable entity, DbConnection connection)
    {
        EnsureAuthorized("delete", entity);
        testDelete(entity, connection);
        ClassMAPTable[] found = (ClassMAPTable[])CGenUtil.rechercher(entity, null, null, connection, string.Empty);
        if (found == null || found.Length == 0)
            throw new InvalidOperationException("Erreur durant la suppression, objet introuvable.");
        found[0].deleteToTableWithHisto(currentUser.getTuppleID(), connection);
    }

    /// <summary>
    /// Portage de UserEJBBean.testDelete : interdit la suppression d'une ClassEtat
    /// (dont la superclasse directe est ClassEtat) déjà validée.
    /// </summary>
    public void testDelete(ClassMAPTable entity, DbConnection connection)
    {
        if (entity == null) return;
        string superClasse = entity.GetType().BaseType?.Name;
        if (!string.Equals(superClasse, "ClassEtat", StringComparison.OrdinalIgnoreCase)) return;

        ClassMAPTable[] liste = (ClassMAPTable[])CGenUtil.rechercher(entity, null, null, connection, string.Empty);
        if (liste == null || liste.Length == 0)
            throw new InvalidOperationException("Objet inexistant");
        if (Utilitaire.stringToInt(liste[0].getValInsert("etat")) >= ConstanteEtat.getEtatValider())
            throw new InvalidOperationException("IMPOSSIBLE DE SUPPRIMER. OBJET DEJA VISER");
    }

    public void deleteObjectMultiple(ClassMAPTable[] entities)
    {
        UtilDB database = new UtilDB();
        using DbConnection connection = database.GetConn();
        if (connection == null) throw new InvalidOperationException("Connexion Oracle indisponible.");
        database.commitOFF();
        try
        {
            foreach (ClassMAPTable entity in entities ?? Array.Empty<ClassMAPTable>())
                deleteObject(entity, connection);
            database.valider();
        }
        catch
        {
            database.annuler();
            throw;
        }
    }

    public void deleteObjetFille(ClassMAPTable entity)
    {
        UtilDB database = new UtilDB();
        using DbConnection connection = database.GetConn();
        if (connection == null) throw new InvalidOperationException("Connexion Oracle indisponible.");
        database.commitOFF();
        try
        {
            deleteObjetFille(entity, connection);
            database.valider();
        }
        catch
        {
            database.annuler();
            throw;
        }
    }

    public void deleteObjetFille(ClassMAPTable entity, DbConnection connection)
    {
        entity.deleteToTableWithHisto(currentUser.getTuppleID(), connection);
    }

    public object createObjectMultiple(ClassMAPTable mother, string motherColumn, ClassMAPTable[] children)
    {
        if (mother is not ClassMere parent || children == null || children.Any(child => child is not ClassFille))
            throw new InvalidOperationException("La création multiple attend une mère et des filles du framework.");

        UtilDB database = new UtilDB();
        using DbConnection connection = database.GetConn();
        if (connection == null) throw new InvalidOperationException("Connexion Oracle indisponible.");
        database.commitOFF();
        try
        {
            parent.setFille(children.Cast<ClassFille>().ToArray());
            object result = createObject(parent, connection);
            database.valider();
            return result;
        }
        catch
        {
            database.annuler();
            throw;
        }
    }

    public void createObjectFilleMultiple(string motherId, string motherColumn, ClassMAPTable[] children)
    {
        UtilDB database = new UtilDB();
        using DbConnection connection = database.GetConn();
        if (connection == null) throw new InvalidOperationException("Connexion Oracle indisponible.");
        database.commitOFF();
        try
        {
            foreach (ClassMAPTable child in children ?? Array.Empty<ClassMAPTable>())
            {
                child.setValChamp(motherColumn, motherId);
                createObject(child, connection);
            }
            database.valider();
        }
        catch
        {
            database.annuler();
            throw;
        }
    }

    public object[] createObjectMultiple(ClassMAPTable[] entities)
    {
        UtilDB database = new UtilDB();
        using DbConnection connection = database.GetConn();
        if (connection == null) throw new InvalidOperationException("Connexion Oracle indisponible.");
        database.commitOFF();
        try
        {
            object[] result = createObjectMultiple(entities, connection);
            database.valider();
            return result;
        }
        catch
        {
            database.annuler();
            throw;
        }
    }

    public object[] createObjectMultiple(ClassMAPTable[] entities, DbConnection connection)
    {
        if (entities == null) return Array.Empty<object>();
        object[] result = new object[entities.Length];
        for (int i = 0; i < entities.Length; i++) result[i] = createObject(entities[i], connection);
        return result;
    }

    public object[] updateObjectMultiple(ClassMAPTable[] children, string motherColumn, string motherId, DbConnection connection)
    {
        if (children == null) return Array.Empty<object>();
        object[] result = new object[children.Length];
        for (int i = 0; i < children.Length; i++)
        {
            children[i].setValChamp(motherColumn, motherId);
            result[i] = string.IsNullOrWhiteSpace(children[i].getTuppleID())
                ? createObject(children[i], connection)
                : updateObject(children[i], connection);
        }
        return result;
    }

    public object updateObjectMultiple(ClassMAPTable mother, string motherColumn, ClassMAPTable[] children, DbConnection connection)
    {
        object result = updateObject(mother, connection);
        foreach (ClassMAPTable child in children ?? Array.Empty<ClassMAPTable>())
        {
            child.setValChamp(motherColumn, mother.getTuppleID());
            if (string.IsNullOrWhiteSpace(child.getTuppleID())) createObject(child, connection);
            else updateObject(child, connection);
        }
        return result;
    }

    public object[] updateObjectMultiple(ClassMAPTable[] entities, DbConnection connection)
    {
        if (entities == null) return Array.Empty<object>();
        object[] updated = new object[entities.Length];
        for (int i = 0; i < entities.Length; i++) updated[i] = updateObject(entities[i], connection);
        return updated;
    }

    public int validerObjectMultiple(ClassEtat[] entities, DbConnection connection)
    {
        int validated = 0;
        foreach (ClassEtat entity in entities ?? Array.Empty<ClassEtat>())
        {
            validerObject(entity, connection);
            validated++;
        }
        return validated;
    }

    public int validerObjectMultiple(ClassEtat[] entities)
    {
        UtilDB database = new UtilDB();
        using DbConnection connection = database.GetConn();
        if (connection == null) throw new InvalidOperationException("Connexion Oracle indisponible.");
        database.commitOFF();
        try
        {
            int result = validerObjectMultiple(entities, connection);
            database.valider();
            return result;
        }
        catch
        {
            database.annuler();
            throw;
        }
    }

    public void validerObjectTous(ClassEtat entity, DbConnection connection)
    {
        object[] rows = CGenUtil.rechercher(entity, new[] { "etat" }, new[] { "1", "1" }, connection, string.Empty);
        foreach (ClassEtat row in rows.Cast<ClassEtat>())
            row.validerObject(currentUser.getTuppleID(), connection);
    }

    public void validerObjectTous(ClassEtat entity)
    {
        UtilDB database = new UtilDB();
        using DbConnection connection = database.GetConn();
        if (connection == null) throw new InvalidOperationException("Connexion Oracle indisponible.");
        database.commitOFF();
        try
        {
            validerObjectTous(entity, connection);
            database.valider();
        }
        catch
        {
            database.annuler();
            throw;
        }
    }

    public void annulerVisa(ClassMAPTable entity)
    {
        UtilDB database = new UtilDB();
        using DbConnection connection = database.GetConn();
        if (connection == null) throw new InvalidOperationException("Connexion Oracle indisponible.");
        database.commitOFF();
        try
        {
            annulerVisa(entity, connection);
            database.valider();
        }
        catch
        {
            database.annuler();
            throw;
        }
    }

    public void annulerVisa(ClassMAPTable entity, DbConnection connection)
    {
        if (entity is not ClassEtat state) throw new InvalidOperationException("L'entité n'est pas une ClassEtat.");
        state.annulerVisa(currentUser.getTuppleID(), connection);
    }

    public void changeState(ClassMAPTable entity, string action)
    {
        UtilDB database = new UtilDB();
        using DbConnection connection = database.GetConn();
        if (connection == null) throw new InvalidOperationException("Connexion Oracle indisponible.");
        database.commitOFF();
        try
        {
            if (entity is not ClassEtat) throw new InvalidOperationException("L'entité n'est pas une ClassEtat.");
            ClassMAPTable stored = entity.getById(entity.getTuppleID(), null, connection);
            if (stored is not ClassEtat state) throw new InvalidOperationException("Objet introuvable.");
            state.changeState(action, currentUser.getTuppleID(), connection);
            database.valider();
        }
        catch
        {
            database.annuler();
            throw;
        }
    }

    public void changeState(ClassMAPTable entity, string action, DbConnection connection)
    {
        if (entity is not ClassEtat) throw new InvalidOperationException("L'entité n'est pas une ClassEtat.");
        ClassMAPTable stored = entity.getById(entity.getTuppleID(), null, connection);
        if (stored is not ClassEtat state) throw new InvalidOperationException("Objet introuvable.");
        state.changeState(action, currentUser.getTuppleID(), connection);
    }

    public string insertMereLierFilles(ClassMere mother, ClassFille child, string[] childIds, string childColumn, string motherColumn)
    {
        UtilDB database = new UtilDB();
        using DbConnection connection = database.GetConn();
        if (connection == null) throw new InvalidOperationException("Connexion Oracle indisponible.");
        database.commitOFF();
        try
        {
            string result = insertMereLierFilles(mother, child, childIds, childColumn, motherColumn, connection);
            database.valider();
            return result;
        }
        catch
        {
            database.annuler();
            throw;
        }
    }

    public string insertMereLierFilles(ClassMere mother, ClassFille child, string[] childIds, string childColumn,
        string motherColumn, DbConnection connection)
    {
        string idList = string.Join(",", (childIds ?? Array.Empty<string>()).Select(id => "'" + id.Replace("'", "''") + "'"));
        ClassFille[] foundChildren = (ClassFille[])CGenUtil.rechercher(child, null, null, connection,
            " AND ID IN (" + (idList.Length == 0 ? "NULL" : idList) + ")");
        mother.setFille(foundChildren);
        mother.createObject(currentUser.getTuppleID(), connection);

        string motherValue = mother.getValInsert(motherColumn);
        foreach (ClassFille childItem in foundChildren)
            childItem.setValChamp(childColumn, motherValue);
        mother.updateToTableWithHisto(currentUser.getTuppleID(), connection);
        return mother.getTuppleID();
    }

    public object dupliquerObject(ClassMAPTable entity, string childClass, string motherColumn)
    {
        UtilDB database = new UtilDB();
        using DbConnection connection = database.GetConn();
        if (connection == null) throw new InvalidOperationException("Connexion Oracle indisponible.");
        database.commitOFF();
        try
        {
            object result = dupliquerObject(entity, childClass, motherColumn, connection);
            database.valider();
            return result;
        }
        catch
        {
            database.annuler();
            throw;
        }
    }

    public object dupliquerObject(ClassMAPTable entity, string childClass, string motherColumn, DbConnection connection)
    {
        entity.setMode("modif");
        return entity.dupliquer(currentUser.getTuppleID(), connection);
    }

    private void EnsureAuthorized(string action, ClassMAPTable entity)
    {
        if (!ActionRole.estAutorise(action, entity))
            throw new InvalidOperationException("Action " + action + " non autorisée sur " + entity.getNomTable() + ".");
        if (!ActionRole.estAutorise(actionRoles, currentUser, action, entity))
            throw new InvalidOperationException("Action " + action + " non autorisée pour " + currentUser.getLoginuser() + " sur " + entity.getNomTable() + ".");
    }

    private object ChangeStateWithOwnConnection(ClassMAPTable entity, Func<ClassEtat, DbConnection, object> action)
    {
        UtilDB database = new UtilDB();
        using DbConnection connection = database.GetConn();
        if (connection == null) throw new InvalidOperationException("Connexion Oracle indisponible.");
        database.commitOFF();
        try
        {
            if (entity is not ClassEtat state) throw new InvalidOperationException("L'entité n'est pas une ClassEtat.");
            object result = action(state, connection);
            database.valider();
            return result;
        }
        catch
        {
            database.annuler();
            throw;
        }
    }

    private static MapUtilisateur CreateDefaultUser()
    {
        MapUtilisateur user = new MapUtilisateur();
        user.setRefuser("0");
        user.setLoginuser("cinema");
        user.setNomuser("Cinema");
        user.setIdrole("dg");
        user.setRang(9);
        user.setAdruser("*");
        return user;
    }
}
