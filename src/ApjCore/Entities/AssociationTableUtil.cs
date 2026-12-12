using System;
using System.Data.Common;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.AssociationTableUtil.</summary>
    public class AssociationTableUtil : GenUtil
    {
        public AssociationTableUtil()
            : base("AssociationTable", "ApjCore.Bean.AssociationTable")
        {
        }

        public override object[] resultatLimit(int numBloc, DbDataReader rs)
        {
            throw new NotSupportedException("Method resultatLimit() not yet implemented.");
        }

        public AssociationTable[] findAssociationTable(string id, string t1, string t2, string vueLettre, string vueComplet, string tUnion)
        {
            try
            {
                int[] a = new int[] { 1, 2, 3, 4, 5, 6 };
                object[] val = new string[] { id, t1, t2, tUnion, vueLettre, vueComplet };
                return (AssociationTable[])rechercher(a, val);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                throw new Exception("Erreur dans AssociationTableUtil " + ex.Message);
            }
        }
    }
}
