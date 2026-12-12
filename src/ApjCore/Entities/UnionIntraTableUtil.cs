using System.Data.Common;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.UnionIntraTableUtil.</summary>
    public class UnionIntraTableUtil : GenUtil
    {
        public UnionIntraTableUtil()
            : base("unionIntraTable", "ApjCore.Bean.UnionIntraTable")
        {
        }

        public override object[] resultatLimit(int numBloc, DbDataReader rs)
        {
            throw new System.NotSupportedException("Method resultatLimit() not yet implemented.");
        }
    }
}
