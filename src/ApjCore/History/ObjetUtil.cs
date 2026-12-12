using System;
using System.Collections.Generic;
using System.Data.Common;
using ApjCore.Bean;

namespace ApjCore.Historique
{
    /// <summary>Portage de historique.ObjetUtil.</summary>
    public class ObjetUtil : GenUtil
    {
        public ObjetUtil()
            : base("objet")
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
                List<Objet> vect = new List<Objet>();
                while (rs.Read())
                {
                    vect.Add(new Objet(rs.GetString(1), rs.GetString(2)));
                }
                return vect.ToArray();
            }
            catch (Exception s)
            {
                Console.WriteLine("Resultat " + s.Message);
                return null;
            }
        }
    }
}
