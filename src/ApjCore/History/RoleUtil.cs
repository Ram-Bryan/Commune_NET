using System;
using System.Collections.Generic;
using System.Data.Common;
using ApjCore.Bean;

namespace ApjCore.Historique
{
    /// <summary>Portage de historique.RoleUtil.</summary>
    public class RoleUtil : GenUtil
    {
        public RoleUtil()
            : base("roles")
        {
        }

        public MapRoles rechercheById(int id)
        {
            MapRoles[] res = (MapRoles[])rechercher(1, id.ToString());
            return res[0];
        }

        public MapRoles rechercheByDesc(string desc)
        {
            MapRoles[] res = (MapRoles[])rechercher(2, desc);
            return res[0];
        }

        public override object[] resultatGen(DbDataReader rs)
        {
            try
            {
                List<MapRoles> vect = new List<MapRoles>();
                while (rs.Read())
                {
                    vect.Add(new MapRoles(rs.GetString(1), rs.GetString(0)));
                }
                return vect.ToArray();
            }
            catch (Exception s)
            {
                Console.WriteLine("Resultat " + s.Message);
                return null;
            }
        }

        public override object[] resultatLimit(int numBloc, DbDataReader rs)
        {
            return null;
        }
    }
}
