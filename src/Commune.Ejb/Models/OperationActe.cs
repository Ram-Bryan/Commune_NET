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
    CIN,
    AUTRE
}

public static class OperationActeRegistry
{
    public static string Operation(OperationActe operation) => ConstanteCommune.Operation(operation);
    public static OperationActe Parse(string operation) => ConstanteCommune.ParseOperation(operation);
}
