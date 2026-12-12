using System;
using System.Collections.Generic;
using ApjCore.Bean;

namespace ApjCore.Abstractions
{
    /// <summary>
    /// Remplace les dépendances du framework Java vers utilisateur.Utilisateur / MapUtilisateur.
    /// Le framework .NET ne doit pas connaître les entités métier.
    /// </summary>
    public interface ICurrentUser
    {
        string GetTuppleID();
        string GetLoginuser();
        string GetIdrole();
        int GetRang();
        string GetNomuser();
        string GetAdruser();
        bool IsSuperUser();
    }

    /// <summary>
    /// Remplace user.UserEJB du projet Java. Seules les opérations utiles au socle P0
    /// sont exposées ici ; les méthodes métier seront ajoutées par les couches supérieures.
    /// </summary>
    public interface IUserEjb
    {
        string getTuppleID();
        string GetLangue();
        string GetTraduction(string mot);
        string GetHomePageUrl();
        string GetHome_page();
        bool IsSuperUser();

        /// <summary>Validation d'un objet (équivalent de UserEJB.validerObject).</summary>
        void validerObject(ClassMAPTable objet);
    }

    /// <summary>
    /// Remplace user.UserEJBBean pour les rares endroits du socle qui le référencent.
    /// </summary>
    public interface IUserEjbBean : IUserEjb
    {
    }

    /// <summary>
    /// Accès à la configuration applicative (ex apj.properties / CynthiaConf).
    /// </summary>
    public interface IApjConfiguration
    {
        string Get(string key);
        string Get(string key, string defaultValue);
        IDictionary<string, string> All { get; }
    }

    /// <summary>
    /// Journalisation minimaliste, remplaçant utilitaire.Log.
    /// </summary>
    public interface IApjLogger
    {
        void Debug(string message);
        void Info(string message);
        void Warn(string message, Exception exception = null);
        void Error(string message, Exception exception = null);
    }
}
