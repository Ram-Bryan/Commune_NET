using System.Collections.Generic;
using System.IO;

namespace ApjCore.ImportUtils
{
    /// <summary>Portage de importUtils.inputStreamTranslater.InputStreamTranslater.</summary>
    public interface InputStreamTranslater
    {
        List<Dictionary<string, string>> translate(Stream input, string[] champs, bool avecEntete);
    }
}
