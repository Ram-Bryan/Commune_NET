namespace ApjCore.Utilitaire
{
    /// <summary>Portage de utilitaire.ConstanteRecette.</summary>
    public static class ConstanteRecette
    {
        private static string lcrecette = "LigneCreditRecette";
        private static string lcRecetteOr = "LCDETAILRECETTEOR";
        private static string lcRecetteMvt = "LCDETAILRECETTEMVTCAISSE";
        private static string lcDetailRecette = "LCDETAILSRECETTE";
        private static string or = "ORDONNERRECETTE";
        private static string visaOr = "VISAOR";
        private static string orFacture = "orFacture";

        public static string getLcrecette() { return lcrecette; }
        public static string getLcRecetteOr() { return lcRecetteOr; }
        public static string getLcRecetteMvt() { return lcRecetteMvt; }
        public static string getLcDetailRecette() { return lcDetailRecette; }
        public static string getOr() { return or; }
        public static string getVisaOr() { return visaOr; }
        public static string getOrFacture() { return orFacture; }
    }
}
