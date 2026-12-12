namespace ApjCore.Utilitaire
{
    /// <summary>Portage de utilitaire.TypeAPayerEnum.</summary>
    public enum TypeAPayerEnum
    {
        ECOLAGE,
        INSCRIPTION,
        ASSURANCE
    }

    public static class TypeAPayerEnumExtensions
    {
        public static string id(this TypeAPayerEnum value)
        {
            switch (value)
            {
                case TypeAPayerEnum.ECOLAGE: return "TAP1";
                case TypeAPayerEnum.INSCRIPTION: return "TAP2";
                case TypeAPayerEnum.ASSURANCE: return "TAP3";
                default: return null;
            }
        }

        public static double montant(this TypeAPayerEnum value)
        {
            switch (value)
            {
                case TypeAPayerEnum.ECOLAGE: return 1610000.0;
                case TypeAPayerEnum.INSCRIPTION: return 145000.0;
                case TypeAPayerEnum.ASSURANCE: return 20000.0;
                default: return 0.0;
            }
        }
    }
}
