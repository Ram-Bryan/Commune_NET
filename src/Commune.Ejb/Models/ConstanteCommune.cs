namespace commune;

/// <summary>Constantes métier du projet COMMUNE (cf. docs/projet.md §4).</summary>
public static class ConstanteCommune
{
    public const string TypeNaissance = "NAISSANCE";
    public const string TypeDeces = "DECES";
    public const string TypeMariage = "MARIAGE";
    public const string TypeDivorce = "DIVORCE";
    public const string TypeResidence = "RESIDENCE";
    public const string TypeCertification = "CERTIFICATION";
    public const string TypeLegalisation = "LEGALISATION";
    public const string TypeDemenagement = "DEMENAGEMENT";
    public const string TypeCin = "CIN";
    public const string TypeAutre = "AUTRE";
    public const int AgeMinimumMariage = 18;
    public const int AgeMinimumCin = 18;

    public static string Operation(OperationActe operation)
    {
        if (!Enum.IsDefined(operation))
            throw new InvalidOperationException("Opération d'acte inconnue.");
        return operation.ToString();
    }

    public static OperationActe ParseOperation(string operation)
    {
        if (!Enum.TryParse(operation?.Trim(), true, out OperationActe parsed)
            || !Enum.IsDefined(parsed))
            throw new InvalidOperationException("Opération d'acte inconnue : " + operation);
        return parsed;
    }
}
