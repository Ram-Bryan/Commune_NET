using System;
using System.Collections.Generic;
using System.Data.Common;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.TypeObjetUtil.</summary>
    public class TypeObjetUtil : GenUtil
    {
        public TypeObjet[] findTypeObjet(string nomTable, string id, string typ)
        {
            try
            {
                TypeObjetUtil to = new TypeObjetUtil();
                to.setNomTable(nomTable);
                int[] a = new int[] { 1, 2 };
                object[] val = new object[a.Length];
                val[0] = id;
                val[1] = typ;
                return (TypeObjet[])to.rechercher(a, val);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public override object[] resultatLimit(int numBloc, DbDataReader rs)
        {
            throw new NotSupportedException("Method resultatLimit() not yet implemented.");
        }

        public override object[] resultatGen(DbDataReader rs)
        {
            try
            {
                List<TypeObjet> vect = new List<TypeObjet>();
                while (rs.Read())
                {
                    vect.Add(new TypeObjet(rs.GetString(0), rs.GetString(1), rs.GetString(2)));
                }
                return vect.ToArray();
            }
            catch (Exception s)
            {
                Console.Error.WriteLine("Resultat " + s.Message);
                return null;
            }
        }
    }
}
