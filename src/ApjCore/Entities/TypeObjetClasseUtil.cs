using System;
using System.Collections.Generic;
using System.Data.Common;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.TypeObjetClasseUtil.</summary>
    public class TypeObjetClasseUtil : GenUtil
    {
        private const long serialVersionUID = -3722295495031696148L;

        public TypeObjetClasse[] findTypeObjetClasse(string nomTable, string id, string val, string desc, string idParent)
        {
            try
            {
                TypeObjetClasseUtil to = new TypeObjetClasseUtil();
                to.setNomTable(nomTable);
                int[] a = new int[] { 1, 2, 3, 4 };
                object[] valeurs = new object[a.Length];
                valeurs[0] = id;
                valeurs[1] = val;
                valeurs[2] = desc;
                valeurs[3] = idParent;
                return (TypeObjetClasse[])to.rechercher(a, valeurs, "ORDER BY VAL ASC");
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
                List<TypeObjetClasse> vect = new List<TypeObjetClasse>();
                while (rs.Read())
                {
                    vect.Add(new TypeObjetClasse(rs.GetString(0), rs.GetString(1), rs.GetString(2), rs.GetString(3)));
                }
                return vect.ToArray();
            }
            catch (Exception s)
            {
                Console.Error.WriteLine("Resultat TypeObjetClasse" + s.Message);
                return null;
            }
        }
    }
}
