# Recette — scénarios du §8

Ce document liste les scénarios de recette de [`projet.md`](projet.md#8-données-de-démonstration-et-recette)
et l'état de leur vérification.

La base Oracle de l'environnement de développement n'était pas démarrée lors de la
dernière passe (`ORA-01034` / `ORA-27101`). Les statuts ci-dessous distinguent donc
la vérification statique du code de l'exécution réelle sur Oracle.

| # | Scénario | Résultat attendu | Vérification statique | Exécution Oracle |
|---|----------|------------------|-----------------------|------------------|
| 1 | Naissance d'un enfant | Résidence ouverte au logement de la mère | `Acte.AppliquerEffets` (NAISSANCE) | À rejouer |
| 2 | Décès d'un époux | Personne décédée, mariage terminé, absente de `RESIDENCE_ACTUELLE` | `Acte.AppliquerEffets` (DECES) | À rejouer |
| 3 | Mariage avec un époux extérieur | 1 personne créée, 2 actes, 1 mariage et 1 résidence après visa | `Acte`, `Mariage`, `Residence` | À rejouer |
| 4 | Déménagement d'une famille puis d'un seul enfant | Historique des logements enrichi | `Acte.AppliquerEffets` (DEMENAGEMENT) | À rejouer |
| 5 | Déménagement d'une personne étrangère au groupe | **Refusé** | Règle « mpivady sy zanaka ihany » | À rejouer |
| 6 | CIN puis renouvellement | Chaîne par `ID_ACTE_PRECEDENT` | `Acte.Prepare` (CIN) | À rejouer |
| 7 | Certification sans attestation exigée | **Refusée**, attestation non enregistrée | `Acte.CreerCertificationOuLegalisation` | À rejouer |
| 8 | Mariage d'une personne déjà mariée | **Refusé** | `Mariage` / `Acte.CheckVisa` | À rejouer |
| 9 | Suppression d'un acte visé | **Refusée** | `Acte.controlerDelete` | À rejouer |
| 10 | Tableau de bord des recettes | Seuls les actes visés sont comptés | Vue `RECETTE_ACTE` / `DASHBOARD_LIB` | À rejouer |
| 11 | Certification d'un acte visé / non visé | Acceptée / **refusée** | `Acte.RequireCibleValidee` | À rejouer |
| 12 | Certification d'une certification ou légalisation | **Refusée** | `Acte.RequireCibleValidee` | À rejouer |
| 13 | Deux légalisations du même acte | **Acceptées**, statut affiché avec `×2` | `ActeStatut.PourCible` | À rejouer |
| 14 | Suppression d'un acte visé ou utilisé comme cible | **Refusée** | `Acte.controlerDelete` | À rejouer |
| 15 | Opération retirée de `OperationActe` mais encore en base | Le démarrage échoue | `ConstanteCommune` / `ConstanteCommune.ParseOperation` | À rejouer |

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
- La fiche d'acte affiche les libellés joints (`ACTE_LIB`), dont « Demandé par ».
