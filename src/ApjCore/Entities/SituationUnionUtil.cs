using System;
using System.Data.Common;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.SituationUnionUtil.</summary>
    public class SituationUnionUtil : GenUtil
    {
        public SituationUnionUtil()
            : base("situationDedBc", "ApjCore.Bean.SituationUnion")
        {
        }

        public SituationUnion[] findSituationUnion(string nomTable, string id)
        {
            setNomTable(nomTable);
            return (SituationUnion[])rechercher(1, id);
        }

        public override object[] resultatLimit(int numBloc, DbDataReader rs)
        {
            throw new NotSupportedException("Method resultatLimit() not yet implemented.");
        }
    }
}
