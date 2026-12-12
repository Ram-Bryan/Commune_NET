using System;
using System.Globalization;
using System.IO;
using ApjCore.Utilitaire;

namespace ApjCore.I18n
{
    /// <summary>
    /// Portage de i18n.i18nProperties.
    /// En Java, ResourceBundle charge un fichier de propriétés localisé.
    /// En .NET, on résout le même fichier (base[_locale].properties) à partir
    /// du répertoire de l'application, puis du répertoire courant.
    /// </summary>
    public class I18nProperties
    {
        private CultureInfo locale;
        private Properties resourceBundle;

        public CultureInfo getLocale() { return locale; }

        public void setLocale(string local)
        {
            // Fidélité : la méthode Java est vide (le locale reste inchangé).
        }

        public Properties getResourceBundle() { return resourceBundle; }

        public void setResourceBundle(string resourceBundle)
        {
            this.resourceBundle = LoadBundle(resourceBundle, getLocale());
        }

        private static Properties LoadBundle(string name, CultureInfo culture)
        {
            Properties result = new Properties();
            if (string.IsNullOrEmpty(name))
            {
                return result;
            }
            string[] candidates = new string[]
            {
                name + "_" + (culture == null ? CultureInfo.CurrentCulture.Name : culture.Name),
                name
            };
            foreach (string candidate in candidates)
            {
                foreach (string dir in new string[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory(), Path.Combine(Directory.GetCurrentDirectory(), "..") })
                {
                    string path = Path.Combine(dir ?? ".", candidate + ".properties");
                    if (File.Exists(path))
                    {
                        using (FileStream stream = File.OpenRead(path))
                        {
                            result.Load(stream);
                        }
                        return result;
                    }
                }
            }
            return result;
        }
    }
}
