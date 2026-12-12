using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ApjCore.Fichiers
{
    /// <summary>Portage de fichiers.Lecture.</summary>
    public static class Lecture
    {
        public static List<string> lireFichier(string cheminFichier)
        {
            if (cheminFichier == null || cheminFichier.Length == 0)
            {
                throw new Exception("Chemin invalide");
            }
            List<string> liste = new List<string>();
            Encoding iso = Encoding.GetEncoding("ISO-8859-1");
            using (FileStream inputStream = new FileStream(cheminFichier, FileMode.Open, FileAccess.Read))
            using (StreamReader buffer = new StreamReader(inputStream, iso))
            {
                string ligne;
                while ((ligne = buffer.ReadLine()) != null)
                {
                    liste.Add(ligne);
                }
            }
            return liste;
        }

        public static void writetofile(string path, string element)
        {
            using (StreamWriter writer = new StreamWriter(new FileStream(path, FileMode.Create, FileAccess.Write), new UTF8Encoding(false)))
            {
                writer.Write(element);
            }
        }
    }
}
