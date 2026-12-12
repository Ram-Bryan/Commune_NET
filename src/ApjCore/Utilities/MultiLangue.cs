using System;
using System.Collections.Generic;
using System.IO;

namespace ApjCore.Utilitaire
{
    /// <summary>Portage de utilitaire.MultiLangue.</summary>
    public static class MultiLangue
    {
        public static Dictionary<string, string> fileToHash(TextReader fileReader)
        {
            Dictionary<string, string> result = new Dictionary<string, string>();
            try
            {
                using (fileReader)
                {
                    string ligne;
                    while ((ligne = fileReader.ReadLine()) != null)
                    {
                        string[] paires = ligne.Split(new string[] { ";;" }, StringSplitOptions.None);
                        foreach (string paire in paires)
                        {
                            string[] kv = paire.Split(new string[] { "::" }, 2, StringSplitOptions.None);
                            if (kv.Length != 2)
                            {
                                continue;
                            }
                            result[kv[0].Trim()] = kv[1].Trim();
                        }
                    }
                }
            }
            catch (FileNotFoundException e)
            {
                throw new Exception(e.Message, e);
            }
            catch (IOException e)
            {
                throw new Exception(e.Message, e);
            }
            return result;
        }
    }
}
