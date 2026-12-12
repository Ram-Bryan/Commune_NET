using System;
using System.Text;

namespace ApjCore.Utilitaire
{
    /// <summary>
    /// Portage de utilitaire.AlphaUtils.
    /// </summary>
    public static class AlphaUtils
    {
        public static string indexToColumnItr(int index, char[] alphabet)
        {
            if (index <= 0 || alphabet == null || alphabet.Length == 0)
            {
                return string.Empty;
            }
            StringBuilder result = new StringBuilder();
            int value = index;
            while (value > 0)
            {
                value--;
                result.Insert(0, alphabet[value % alphabet.Length]);
                value /= alphabet.Length;
            }
            return result.ToString();
        }

        public static string indexToColumnRec(int index, char[] alphabet)
        {
            if (index <= 0 || alphabet == null || alphabet.Length == 0)
            {
                return string.Empty;
            }
            index--;
            char letter = alphabet[index % alphabet.Length];
            if (index < alphabet.Length)
            {
                return letter.ToString();
            }
            return indexToColumnRec(index / alphabet.Length, alphabet) + letter;
        }

        public static string[] generateSequence(int size)
        {
            if (size <= 0)
            {
                return new string[0];
            }
            string[] result = new string[size];
            for (int i = 0; i < size; i++)
            {
                result[i] = i.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            return result;
        }
    }
}
