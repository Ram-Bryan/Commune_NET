namespace ApjCore.Utilitaire
{
    /// <summary>Portage de utilitaire.CaisseEnum.</summary>
    public enum CaisseEnum
    {
        CAISSEITU,
        EFFETARECEVOIR
    }

    public static class CaisseEnumExtensions
    {
        public static string idcaisse(this CaisseEnum value)
        {
            switch (value)
            {
                case CaisseEnum.CAISSEITU: return "CE000541";
                case CaisseEnum.EFFETARECEVOIR: return "CE000112";
                default: return null;
            }
        }

        public static string desccaisse(this CaisseEnum value)
        {
            switch (value)
            {
                case CaisseEnum.CAISSEITU: return "Caisse ITU";
                case CaisseEnum.EFFETARECEVOIR: return "EffetARecevoir";
                default: return null;
            }
        }
    }
}
