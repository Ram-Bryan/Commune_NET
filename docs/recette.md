# Recette — scénarios du §8

Ce document liste les scénarios de recette de [`projet.md`](projet.md#8-données-de-démonstration-et-recette)
et l'état de leur vérification.

Dernière passe exécutée le 16/12/2026 sur la base Oracle locale, après application de
la migration [`data/6-migration-certification.sql`](../data/6-migration-certification.sql)
(`CERTIFICATION` et `LEGALISATION` ont désormais `PERSONNESMAX = NULL`).

| # | Scénario | Résultat attendu | Vérification statique | Exécution Oracle |
|---|----------|------------------|-----------------------|------------------|
| 1 | Naissance d'un enfant | Résidence ouverte au logement de la mère | `Acte.AppliquerEffets` (NAISSANCE) | À rejouer |
| 2 | Décès d'un époux | Personne décédée, mariage terminé, absente de `RESIDENCE_ACTUELLE` | `Acte.AppliquerEffets` (DECES) | À rejouer — `DATE_DECES` vérifiée séparément |
| 3 | Mariage avec un époux extérieur | 1 personne créée, 2 actes, 1 mariage et 1 résidence après visa | `Acte`, `Mariage`, `Residence` | À rejouer |
| 4 | Déménagement d'une famille puis d'un seul enfant | Historique des logements enrichi | `Acte.AppliquerEffets` (DEMENAGEMENT) | À rejouer |
| 5 | Déménagement d'une personne étrangère au groupe | **Refusé** | Règle « mpivady sy zanaka ihany » | Rejoué — refusé |
| 6 | CIN puis renouvellement | Chaîne par `ID_ACTE_PRECEDENT` | `Acte.Prepare` (CIN) | Rejoué — chaîne ACT003 → nouveau CIN, expiration à 10 ans |
| 7 | Certification sans attestation exigée | **Refusée**, attestation non enregistrée | `Acte.CreerCertificationOuLegalisation` | Rejoué — refusée |
| 8 | Mariage d'une personne déjà mariée | **Refusé** | `Mariage` / `Acte.CheckVisa` | Rejoué — refusé |
| 9 | Suppression d'un acte visé | **Refusée** | `Acte.controlerDelete` | Rejoué — refusée |
| 10 | Tableau de bord des recettes | Seuls les actes visés sont comptés | Vue `RECETTE_ACTE` / `DASHBOARD_LIB` | À rejouer |
| 11 | Certification d'un acte visé / non visé | Acceptée / **refusée** | `Acte.RequireCibleValidee` | Rejoué — visé accepté, non visé refusé |
| 12 | Certification d'une certification ou légalisation | **Refusée** | `Acte.RequireCibleValidee` | Rejoué — refusée |
| 13 | Deux légalisations du même acte | **Acceptées**, statut affiché avec `×2` | `ActeStatut.PourCible` | Rejoué — « Légalisation ×2 » affiché |
| 14 | Suppression d'un acte visé ou utilisé comme cible | **Refusée** | `Acte.controlerDelete` | Rejoué — refusée pour un acte visé (cible de certification) |
| 15 | Opération retirée de `OperationActe` mais encore en base | Le démarrage échoue | `ConstanteCommune` / `ConstanteCommune.ParseOperation` | À rejouer |

## Contrôles complémentaires exécutés le 16/12/2026

- Création d'une personne avec résidence initiale → résidence bien créée.
- Création d'un acte avec montant personnalisé → montant conservé.
- Modification d'un acte → montant posté et commune choisie conservés.
- Montant négatif → refusé.
- Certification d'un mariage avec 2 personnes → acceptée, 2 personnes héritées, montant 3 000 Ar.
- Certification d'une certification → refusée.
- Certification sans attestation → refusée.
- Suppression d'un acte visé → refusée.
- Tentative de modification de `DATE_DECES` → date conservée.
- Visa d'une naissance sans logement → avertissement affiché sur la fiche.
- Mariage d'une personne déjà mariée → refusé (« L'un des époux a déjà un mariage ouvert. »).
- Déménagement avec deux personnes non reliées → refusé (« Les personnes déplacées doivent être reliées par un mariage ouvert ou un lien de filiation. »).
- Renouvellement CIN → `ID_ACTE_PRECEDENT` renseigné et date d'expiration calculée à 10 ans.
- Certification d'un acte non visé → refusée (« L'acte cible doit être visé. »).
- Deux légalisations du même acte → acceptées, puis « Légalisation ×2 » sur la fiche de l'acte cible.
- Suppression d'un acte visé servant de cible → refusée.
- Cartes personne/logement → requêtes `/geo/communes`, `/geo/fokontany`, `/geo/logements` OK, aucune erreur console.

## Corrections couvertes par la passe

- Les neuf opérations restent déclarées dans `ConstanteCommune` ; `TYPE_ACTE.operation`
  pilote toujours l'analyse.
- L'attestation reste une exigence de requête, jamais persistée.
- La saisie d'acte reste un formulaire complet ; le serveur efface les champs non
  pertinents pour le type.
- La certification et la légalisation reprennent toutes les personnes de la cible ;
  leur `PERSONNESMAX` est `NULL` dans le jeu de démonstration.
- `DATE_DECES` n'est écrite que par l'effet d'un acte de décès.
- `MONTANT` est copié du tarif à la création, figé, modifiable avant le visa et
  conservé lors d'une modification.
- La commune de délivrance est choisissable, avec repli serveur sur la résidence,
  le demandeur ou le logement de destination.
- La fiche d'acte affiche les libellés joints (`ACTE_LIB`), dont « Demandé par »,
  et masque les identifiants techniques vides.
