using System.Data.Common;
using ApjCore.Bean;
using ApjCore.Historique;
using utilisateur;

namespace user;

public interface UserEJB
{
    MapUtilisateur getUser();
    object[] getData(ClassMAPTable entity, string query, DbConnection connection);
    ActionRole[] getActionRole();
    void setActionRole(ActionRole[] actionRoles);
    void testLogin(string user, string pass, string interim, string service);
    void testLogin(string user, string pass, string interim, string service, DbConnection connection);
    object createObject(ClassMAPTable entity);
    object createObject(ClassMAPTable entity, DbConnection connection);
    object updateObject(ClassMAPTable entity);
    object updateObject(ClassMAPTable entity, DbConnection connection);
    object updateObjectSimple(ClassMAPTable entity);
    object updateObjectSimple(ClassMAPTable entity, DbConnection connection);
    object validerObject(ClassMAPTable entity);
    object validerObject(ClassMAPTable entity, DbConnection connection);
    object rejeterObject(ClassMAPTable entity, ClassMAPTable mother);
    object cloturerObject(ClassMAPTable entity);
    object cloturerObject(ClassMAPTable entity, DbConnection connection);
    object payerObject(ClassMAPTable entity);
    object payerObject(ClassMAPTable entity, DbConnection connection);
    object annulerObject(ClassMAPTable entity);
    object annulerObject(ClassMAPTable entity, DbConnection connection);
    object finaliser(ClassMAPTable entity);
    object finaliser(ClassMAPTable entity, DbConnection connection);
    void deleteObject(ClassMAPTable entity);
    void deleteObject(ClassMAPTable entity, DbConnection connection);
    void deleteObjectMultiple(ClassMAPTable[] entities);
    void deleteObjetFille(ClassMAPTable entity);
    void deleteObjetFille(ClassMAPTable entity, DbConnection connection);
    object createObjectMultiple(ClassMAPTable mother, string motherColumn, ClassMAPTable[] children);
    object[] createObjectMultiple(ClassMAPTable[] entities);
    object[] createObjectMultiple(ClassMAPTable[] entities, DbConnection connection);
    void createObjectFilleMultiple(string motherId, string motherColumn, ClassMAPTable[] children);
    object[] updateObjectMultiple(ClassMAPTable[] children, string motherColumn, string motherId, DbConnection connection);
    object updateObjectMultiple(ClassMAPTable mother, string motherColumn, ClassMAPTable[] children, DbConnection connection);
    object[] updateObjectMultiple(ClassMAPTable[] entities, DbConnection connection);
    int validerObjectMultiple(ClassEtat[] entities, DbConnection connection);
    int validerObjectMultiple(ClassEtat[] entities);
    void validerObjectTous(ClassEtat entity, DbConnection connection);
    void validerObjectTous(ClassEtat entity);
    void annulerVisa(ClassMAPTable entity);
    void annulerVisa(ClassMAPTable entity, DbConnection connection);
    void changeState(ClassMAPTable entity, string action);
    void changeState(ClassMAPTable entity, string action, DbConnection connection);
    string insertMereLierFilles(ClassMere mother, ClassFille child, string[] childIds, string childColumn, string motherColumn);
    string insertMereLierFilles(ClassMere mother, ClassFille child, string[] childIds, string childColumn, string motherColumn, DbConnection connection);
    object dupliquerObject(ClassMAPTable entity, string childClass, string motherColumn);
    object dupliquerObject(ClassMAPTable entity, string childClass, string motherColumn, DbConnection connection);
}
