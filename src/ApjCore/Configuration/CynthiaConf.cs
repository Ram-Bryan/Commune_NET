using System;
using ApjCore.Utilitaire;

namespace ApjCore.Configuration
{
    /// <summary>
    /// Portage de configuration.CynthiaConf.
    /// En Java, la configuration est chargée depuis "apj.properties" via le
    /// ClassLoader. En .NET, elle est résolue par PropertiesLoader (répertoire
    /// de l'application puis répertoire courant).
    /// </summary>
    public static class CynthiaConf
    {
        public static Properties properties = new Properties();

        /// <summary>Équivalent de ClassLoader : conservé pour compatibilité d'API.</summary>
        public static Type classLoader = typeof(CynthiaConf);

        public static Properties load()
        {
            try
            {
                if (properties == null || properties.AsDictionary().Count == 0)
                {
                    properties = PropertiesLoader.GetInstance().GetProperties();
                }
                return properties;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("CynthiaConf.load : " + ex.Message);
                return null;
            }
        }
    }
}
