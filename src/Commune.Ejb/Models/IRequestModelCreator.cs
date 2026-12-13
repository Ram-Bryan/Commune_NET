using System.Data.Common;
using ApjCore.Bean;

namespace commune;

public interface IRequestModelCreator
{
    ClassMAPTable CreateFromRequest(string user, DbConnection connection,
        IReadOnlyDictionary<string, string> request, ClassMAPTable[] children);
}