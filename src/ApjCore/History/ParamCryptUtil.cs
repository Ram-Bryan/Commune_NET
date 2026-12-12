using System;
using System.Collections.Generic;
using System.Data.Common;
using ApjCore.Bean;

namespace ApjCore.Historique
{
    /// <summary>Portage de historique.ParamCryptUtil.</summary>
    public class ParamCryptUtil : GenUtil
    {
        public ParamCryptUtil()
            : base("ParamCrypt")
        {
        }

        public ParamCryptUtil(DbConnection c)
            : base("ParamCrypt", c)
        {
        }

        public override object[] resultatGen(DbDataReader rs)
        {
            try
            {
                List<ParamCrypt> vect = new List<ParamCrypt>();
                while (rs.Read())
                {
                    vect.Add(new ParamCrypt(rs.GetString(0), rs.GetInt32(1), rs.GetInt32(2), rs.GetString(3)));
                }
                return vect.ToArray();
            }
            catch (Exception s)
            {
                Console.WriteLine("Recherche ParamCrypt " + s.Message);
                return null;
            }
        }

        public override object[] resultatLimit(int numBloc, DbDataReader rs)
        {
            throw new NotSupportedException("Method resultatLimit() not yet implemented.");
        }
    }
}
