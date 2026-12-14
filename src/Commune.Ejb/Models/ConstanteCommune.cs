namespace commune;

/// <summary>
/// Constantes et registre des opérations d'acte (cf. docs/projet.md §4).
/// Le registre centralise les neuf opérations et les politiques qui en
/// découlent : aucun nom d'opération ne doit être codé en dur ailleurs.
/// </summary>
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

    /// <summary>Certification et légalisation visent un autre acte.</summary>
    public static bool EstCible(OperationActe? operation)
        => operation is OperationActe.CERTIFICATION or OperationActe.LEGALISATION;

    /// <summary>
    /// Stratégie d'aide à la sélection des personnes, consommée par la saisie :
    /// mariage = contrôle des liens, divorce = conjoint actuel, déménagement =
    /// foyer (conjoint, enfants, même logement).
    /// </summary>
    public static string StrategiePersonnes(OperationActe? operation) => operation switch
    {
        OperationActe.MARIAGE => "mariage",
        OperationActe.DIVORCE => "conjoint",
        OperationActe.DEMENAGEMENT => "foyer",
        _ => "aucune"
    };

    public static string LibelleAttestation(OperationActe? operation)
        => operation == OperationActe.LEGALISATION
            ? "J'atteste que le signataire est présent"
            : "J'atteste avoir vu l'original et la copie";

    public static string LibelleStatut(OperationActe? operation)
        => operation == OperationActe.LEGALISATION ? "Légalisé" : "Certifié";

    /// <summary>Résumé pédagogique affiché en tête de la saisie.</summary>
    public static string ResumeSaisie(OperationActe? operation, TypeActe type)
    {
        string personnes = type == null
            ? "1 personne"
            : type.personnesmax.HasValue
                ? type.personnesmin + " à " + type.personnesmax.Value + " personne(s)"
                : type.personnesmin + " personne(s) au minimum";
        int age = type?.ageminimum ?? 18;

        return operation switch
        {
            OperationActe.NAISSANCE =>
                "Personne concernée : le nouveau-né. La date de l'événement et le logement sont facultatifs ; "
                + "la résidence sera déduite de l'acte, sinon de la mère ou du père.",
            OperationActe.DECES =>
                "Personne concernée : le défunt. La date du décès est obligatoire. Elle sera enregistrée "
                + "sur la personne au visa de l'acte.",
            OperationActe.MARIAGE =>
                "Deux personnes vivantes, distinctes, non déjà mariées et sans lien parent/enfant, âgées "
                + "d'au moins " + age + " ans. Au moins une doit résider dans la commune de l'acte.",
            OperationActe.DIVORCE =>
                "Deux personnes concernées : la personne choisie et son conjoint actuel. "
                + "Un mariage ouvert entre les deux personnes est obligatoire.",
            OperationActe.RESIDENCE =>
                "Une personne concernée vivante, avec une résidence actuelle.",
            OperationActe.DEMENAGEMENT =>
                "Une ou plusieurs personnes reliées par un mariage ouvert ou un lien de filiation. "
                + "Le logement de destination est obligatoire et doit être différent du logement actuel. "
                + "La date de début doit être strictement postérieure à la dernière résidence.",
            OperationActe.CIN =>
                "Une personne concernée vivante, âgée d'au moins " + age
                + " ans, sans autre demande de CIN en cours. L'acte précédent sert au renouvellement.",
            OperationActe.CERTIFICATION or OperationActe.LEGALISATION =>
                "Un acte cible visé (ou une désignation) et l'attestation vérifiée. Le nouvel acte reprend "
                + "le demandeur, la commune, la date et les personnes de la cible.",
            _ => "Sélectionnez le type d'acte. Le formulaire reste complet : le serveur ignore et vide "
                + "les champs sans objet pour le type choisi. " + personnes + "."
        };
    }
}
