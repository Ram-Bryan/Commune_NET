using System.Data.Common;

namespace commune;

public interface IRequestModelValidator
{
    void ValidateRequest(IReadOnlyDictionary<string, string> request, DbConnection connection);
}