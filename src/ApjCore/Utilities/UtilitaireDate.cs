using System;

namespace ApjCore.Utilitaire
{
    /// <summary>
    /// Portage de utilitaire.UtilitaireDate.
    /// </summary>
    public static class UtilitaireDate
    {
        public static int differenceEntreDeuxDate(DateTime? debut, DateTime? fin)
        {
            if (!debut.HasValue || !fin.HasValue) return 0;
            return (int)(fin.Value.Date - debut.Value.Date).TotalDays;
        }

        public static DateTime? stringToDate(string format, string daty)
        {
            return Utilitaire.stringDate(daty, format);
        }
    }
}
