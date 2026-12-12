namespace ApjCore.Utilitaire
{
    /// <summary>Portage de utilitaire.ConstanteUser.</summary>
    public static class ConstanteUser
    {
        private const int rangChefDeService = 4;
        private const int rangDG = 9;
        public const int rangDir = 5;
        public const int rangMedecin = 1;
        public static readonly string[] actionParRole = new string[] { "insert", "update", "delete", "validate" };
        public static readonly string[] listePacquet = new string[] { "tous", "vente", "achat", "paie", "compta", "stock" };
        public static readonly string[] listePacquetID = new string[] { "", "vente", "achat", "paie", "compta", "stock" };

        public static int getRangDG() { return 9; }
        public static int getRangChefDeService() { return 4; }
    }
}
