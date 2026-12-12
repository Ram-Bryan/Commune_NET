using System.Data.Common;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.UploadCv.</summary>
    public class UploadCv : UploadPj
    {
        public UploadCv()
        {
            setNomTable("CV_SCAN_UPLOAD");
        }

        public override void construirePK(DbConnection c)
        {
            preparePk("CVSCAN", "getsequploadscancv");
            setId(makePK(c));
        }
    }
}
