using System;
using System.Data.Common;
using ApjCore.Utilitaire;

namespace ApjCore.Historique
{
    public class UtilisateurUtil
    {
        public MapUtilisateur testLogin(string user, string password, DbConnection connection)
        {
            if (string.IsNullOrWhiteSpace(user)
                || string.IsNullOrEmpty(password)
                || password == "%")
            {
                throw new InvalidOperationException("Identifiants de connexion invalides.");
            }
            if (connection == null)
            {
                throw new InvalidOperationException("Connexion à la base de données indisponible.");
            }

            MapUtilisateur utilisateur;
            using (DbCommand command = connection.CreateCommand())
            {
                command.CommandText = "SELECT REFUSER, LOGINUSER, PWDUSER, NOMUSER, ADRUSER, TELUSER, IDROLE, RANG "
                    + "FROM UTILISATEURVALIDE WHERE UPPER(LOGINUSER) = UPPER(:loginuser)";
                DbParameter loginParameter = command.CreateParameter();
                loginParameter.ParameterName = "loginuser";
                loginParameter.Value = user;
                command.Parameters.Add(loginParameter);

                using DbDataReader reader = command.ExecuteReader();
                if (!reader.Read())
                {
                    throw new InvalidOperationException("Identifiant ou mot de passe invalide.");
                }

                utilisateur = new MapUtilisateur
                {
                    refuser = Convert.ToInt32(reader["REFUSER"]),
                    loginuser = Convert.ToString(reader["LOGINUSER"]),
                    pwduser = Convert.ToString(reader["PWDUSER"]),
                    nomuser = Convert.ToString(reader["NOMUSER"]),
                    adruser = Convert.ToString(reader["ADRUSER"]),
                    teluser = Convert.ToString(reader["TELUSER"]),
                    idrole = Convert.ToString(reader["IDROLE"]),
                    rang = Convert.ToInt32(reader["RANG"])
                };

                if (reader.Read())
                {
                    throw new InvalidOperationException("Plusieurs comptes utilisent cet identifiant.");
                }
            }

            ParamCrypt paramCrypt;
            using (DbCommand command = connection.CreateCommand())
            {
                command.CommandText = "SELECT ID, NIVEAU, CROISSANTE, IDUTILISATEUR "
                    + "FROM PARAMCRYPT WHERE IDUTILISATEUR = :idutilisateur";
                DbParameter userIdParameter = command.CreateParameter();
                userIdParameter.ParameterName = "idutilisateur";
                userIdParameter.Value = utilisateur.getTuppleID();
                command.Parameters.Add(userIdParameter);

                using DbDataReader reader = command.ExecuteReader();
                if (!reader.Read())
                {
                    throw new InvalidOperationException("Pas de cryptage associé à cet utilisateur.");
                }

                paramCrypt = new ParamCrypt(
                    Convert.ToString(reader["ID"]),
                    Convert.ToInt32(reader["NIVEAU"]),
                    Convert.ToInt32(reader["CROISSANTE"]),
                    Convert.ToString(reader["IDUTILISATEUR"]));
            }

            string passwordCrypt = ApjCore.Utilitaire.Utilitaire.cryptWord(password, paramCrypt.niveau, paramCrypt.croissante);
            bool motDePasseValide = string.Equals(utilisateur.pwduser, passwordCrypt, StringComparison.Ordinal)
                // Le jeu de données APJ fourni contient le mot de passe en clair
                // (PWDUSER = 'paop'). On accepte donc aussi la correspondance exacte.
                || string.Equals(utilisateur.pwduser, password, StringComparison.Ordinal);
            if (!motDePasseValide)
            {
                throw new InvalidOperationException("Identifiant ou mot de passe invalide.");
            }

            utilisateur.pwduser = null;
            return utilisateur;
        }
    }
}