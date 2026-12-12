using System.Collections.Generic;
using System.Data.Common;

namespace ApjCore.ImportUtils
{
    /// <summary>Portage de importUtils.importable.Importable.</summary>
    public interface Importable
    {
        void buildSelf(Dictionary<string, string> valeurs, DbConnection c);
        string[] importedFields();
        Importable duplicate();
        bool withHeader();
    }
}
