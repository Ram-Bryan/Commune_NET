using System;
using System.Collections.Generic;
using System.Data.Common;
using ApjCore.Utilitaire;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.TypeObjetSupprimeUtil.</summary>
    public class TypeObjetSupprimeUtil : GenUtil
    {
        private const long serialVersionUID = 4805940850425269963L;

        public override object[] resultatLimit(int numBloc, DbDataReader rs)
        {
            throw new NotSupportedException("Method resultatLimit() not yet implemented.");
        }

        public override object[] resultatGen(DbDataReader rs)
        {
            try
            {
                List<TypeObjetSupprime> vect = new List<TypeObjetSupprime>();
                while (rs.Read())
                {
                    DateTime? daty = rs.IsDBNull(3) ? (DateTime?)null : rs.GetDateTime(3);
                    vect.Add(new TypeObjetSupprime(rs.GetString(0), rs.GetString(1), rs.GetString(2), daty, rs.IsDBNull(5) ? null : rs.GetString(5), ""));
                }
                return vect.ToArray();
            }
            catch (Exception s)
            {
                Console.Error.WriteLine("Resultat TypeObjetSupprime:" + s.Message);
                return null;
            }
        }
    }
}
