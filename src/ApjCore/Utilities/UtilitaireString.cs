using System;

namespace ApjCore.Utilitaire
{
    /// <summary>
    /// Portage de utilitaire.UtilitaireString.
    /// </summary>
    public static class UtilitaireString
    {
        public static bool testMotDansUnePhrase(string phrase, int indice, string mot)
        {
            if (phrase == null || mot == null) return false;
            if (indice < 0 || indice + mot.Length > phrase.Length) return false;
            return string.Compare(phrase, indice, mot, 0, mot.Length, StringComparison.OrdinalIgnoreCase) == 0;
        }
    }
}
