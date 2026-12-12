using System;
using System.Collections.Generic;
using System.Data.Common;
using ApjCore.Bean;

namespace ApjCore.Historique
{
    /// <summary>Portage de historique.AnnulationUtilisateurUtil.</summary>
    public class AnnulationUtilisateurUtil : GenUtil
    {
        public AnnulationUtilisateurUtil()
            : base("AnnulationUtilisateur")
        {
        }

        public override object[] resultatLimit(int numBloc, DbDataReader rs)
        {
            throw new NotSupportedException("Method resultatLimit() not yet implemented.");
        }

        public override object[] resultatGen(DbDataReader rs)
        {
            try
            {
                List<AnnulationUtilisateur> vect = new List<AnnulationUtilisateur>();
                while (rs.Read())
                {
                    DateTime? d = rs.IsDBNull(2) ? (DateTime?)null : rs.GetDateTime(2);
                    vect.Add(new AnnulationUtilisateur(rs.GetString(0), rs.GetString(1), d));
                }
                return vect.ToArray();
            }
            catch (Exception s)
            {
                Console.WriteLine("AnnulationUtilisateur " + s.Message);
                return null;
            }
        }
    }
}
