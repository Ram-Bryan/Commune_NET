using System.Data.Common;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.CaractTableUtil.</summary>
    public class CaractTableUtil : GenUtil
    {
        public CaractTableUtil()
            : base("caractTable", "ApjCore.Bean.CaractTable")
        {
        }

        public override object[] resultatLimit(int numBloc, DbDataReader rs)
        {
            throw new System.NotSupportedException("Method resultatLimit() not yet implemented.");
        }
    }
}
