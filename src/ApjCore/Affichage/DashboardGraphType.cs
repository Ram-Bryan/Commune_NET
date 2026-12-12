namespace ApjCore.Affichage
{
    /// <summary>Portage de affichage.DashboardGraphType (énumération autonome).</summary>
    public enum DashboardGraphType
    {
        BAR,
        STACKED_BAR,
        LINE,
        PIE,
        DOUGHNUT,
        UNDEFINED,
        CARD,
        KPI
    }

    public static class DashboardGraphTypeExtensions
    {
        public static string getVal(this DashboardGraphType value)
        {
            switch (value)
            {
                case DashboardGraphType.BAR: return "bar";
                case DashboardGraphType.STACKED_BAR: return "bar";
                case DashboardGraphType.LINE: return "line";
                case DashboardGraphType.PIE: return "pie";
                case DashboardGraphType.DOUGHNUT: return "doughnut";
                case DashboardGraphType.UNDEFINED: return "";
                case DashboardGraphType.CARD: return "card";
                case DashboardGraphType.KPI: return "kpi";
                default: return null;
            }
        }
    }
}
