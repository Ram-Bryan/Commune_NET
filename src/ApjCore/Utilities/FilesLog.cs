using System;

namespace ApjCore.Utilitaire
{
    /// <summary>Portage de files.Log.</summary>
    public static class FilesLog
    {
        public static byte afficherTemoin = 1;

        public static void log(string s)
        {
            if (afficherTemoin == 1)
            {
                Console.WriteLine(" Log : " + s);
            }
        }

        public static void setLog(string log)
        {
            if (afficherTemoin != 1)
            {
                Console.WriteLine(" - " + log);
            }
        }

        public static void afficher() { afficherTemoin = 1; }
        public static void masquer() { afficherTemoin = 0; }
        public static void logFile(string s1) { }
    }
}
