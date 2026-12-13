namespace commune;

public enum OperationActe
{
    NAISSANCE,
    DECES,
    MARIAGE,
    DIVORCE,
    DEMENAGEMENT,
    RESIDENCE,
    CERTIFICATION,
    LEGALISATION,
    CIN
}

public static class OperationActeRegistry
{
    public static string Operation(OperationActe operation) => operation.ToString();

    public static OperationActe? Parse(string operation)
    {
        return Enum.TryParse(operation?.Trim(), true, out OperationActe parsed)
            ? parsed
            : null;
    }
}
