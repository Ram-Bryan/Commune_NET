namespace ApjCore.Utilitaire
{
    /// <summary>Portage de utilitaire.ModePaiementEnum.</summary>
    public enum ModePaiementEnum
    {
        CHEQUE,
        ESPECE
    }

    public static class ModePaiementEnumExtensions
    {
        public static string id(this ModePaiementEnum value)
        {
            switch (value)
            {
                case ModePaiementEnum.CHEQUE: return "pay02";
                case ModePaiementEnum.ESPECE: return "pay01";
                default: return null;
            }
        }

        public static string val(this ModePaiementEnum value)
        {
            switch (value)
            {
                case ModePaiementEnum.CHEQUE: return "Cheque";
                case ModePaiementEnum.ESPECE: return "Espece";
                default: return null;
            }
        }
    }
}
