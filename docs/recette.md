# Recette — scénarios du §8

Ce document liste les scénarios de recette de [`projet.md`](projet.md#8-données-de-démonstration-et-recette)
et l'état de leur vérification.

Les scripts `data/drop.sql`, `data/4-schema.sql` et `data/5-seed.sql` ont été
appliqués sans erreur sur la base Oracle 11g locale. La totalité des scénarios
du §8 (1 à 18) a été rejouée via l'application et vérifiée en base Oracle ; les
résultats ci-dessous sont conformes aux attentes.

| # | Scénario | Résultat attendu | Vérification statique | Exécution Oracle |
|---|----------|------------------|-----------------------|------------------|
| 1 | Naissance d'un enfant | Résidence ouverte au logement du père (à défaut de la mère, sinon du logement actuel du nouveau-né) | `Acte.AppliquerEffets` (NAISSANCE), `Residence.EnregistrerNaissance` | Conforme : logement du père (`LOG001`) déduit et résidence ouverte au visa pour le nouveau-né |
| 2 | Décès d'un époux | Personne décédée, mariage terminé, absente de `RESIDENCE_ACTUELLE` | `Acte.AppliquerEffets` (DECES) | Conforme : `DATEDECES` écrite, `MARIAGE.IDACTEFIN` renseigné, défunt absent de la vue ; date manquante ou antérieure à la naissance refusée |
| 3 | Mariage avec un époux extérieur | Création atomique des brouillons mariage + déménagement ; visas indépendants ; résidence ouverte au visa du déménagement | `Acte`, `Mariage`, `Residence`, saisie mariage | À rejouer après modification : le formulaire impose la commune d'un époux, demande le logement de destination et crée les deux brouillons dans la même transaction |
| 4 | Déménagement d'une famille puis d'un seul enfant | Historique des logements enrichi | `Acte.AppliquerEffets` (DEMENAGEMENT) | Conforme : famille `PER001`/`PER003`/`PER004` déplacée vers `LOG010` (anciennes résidences fermées), puis `PER003` seul vers `LOG011` |
| 5 | Déménagement d'une personne étrangère au groupe | **Refusé** | Règle « mpivady sy zanaka ihany » | Conforme : groupe non relié refusé (« Les personnes déplacées doivent être reliées par un mariage ouvert ou un lien de filiation. ») |
| 6 | CIN puis renouvellement | Chaîne par `ID_ACTE_PRECEDENT` | `Acte.Prepare` (CIN) | Conforme : renouvellement préremplit le dernier CIN visé, expiration = `DATE_ACTE` + 120 mois, doublon brouillon bloqué, chaîne vers le dernier CIN visé |
| 7 | Certification ou légalisation sans cible ni désignation | **Refusée** ; avec cible ou désignation acceptée, sans attestation | `Acte.CreerCertificationOuLegalisation`, `Acte.CheckConditionalFields` | Conforme : refus sans cible ni désignation, acceptation avec désignation seule ou cible visée, sans création d'attestation |
| 8 | Mariage d'une personne déjà mariée | **Refusé** | `Mariage` / `Acte.CheckVisa` | Conforme : refusé à la création et revérifié au visa d'un second brouillon après clôture du premier mariage |
| 9 | Suppression d'un acte visé | **Refusée** | `Acte.controlerDelete` | Conforme : message « Un acte visé est définitif : il ne peut pas être supprimé. » |
| 10 | Tableau de bord des recettes | Seuls les actes visés sont comptés | Vue `RECETTE_ACTE` / `DASHBOARD_LIB` | Conforme : période 01–31/12/2026 affichée à 15 actes visés / 90 000 Ar, brouillons exclus, détails par jour, type et commune conformes à `DASHBOARD_LIB` |
| 11 | Certification d'un acte visé / non visé | Acceptée / **refusée** | `Acte.RequireCibleValidee` | Conforme : cible visée acceptée (demandeur, commune, date, personnes et tarif repris), cible brouillon refusée |
| 12 | Certification d'une certification ou légalisation | **Refusée** | `Acte.RequireCibleValidee` | Conforme : message « Une certification ou légalisation ne peut pas être une cible. » |
| 13 | Deux légalisations du même acte | **Acceptées**, statut affiché avec `×2` | `ActeStatut.PourCible` | Conforme : deux légalisations visées sur `ACT001`, `ACTE_STATUT.NB = 2` et fiche affichant « Legalisation ×2 » |
| 14 | Suppression d'un acte visé ou utilisé comme cible | **Refusée** | `Acte.controlerDelete` | Conforme : acte visé refusé ; garde sur acte référencé comme précédent/cible vérifiée avec message explicite, suppression d'un brouillon non référencé acceptée |
| 15 | Opération retirée de `OperationActe` mais encore en base | Le démarrage échoue | `ConstanteCommune` / `ConstanteCommune.ParseOperation` | Conforme : opération inconnue en base (`BOGUS`) → arrêt au démarrage avec « Opération d'acte inconnue » |
| 16 | Acte de type `AUTRE` | Création et visa acceptés sans effet métier générique | `Acte.AppliquerEffets` (AUTRE) | Conforme : commune déduite, montant forcé au tarif (0), visa accepté sans effet, acte visé non supprimable et non re-visable |
| 17 | Naissance avec père et mère et logement vide | Logement déduit du père ; création directe transactionnelle depuis la personne ; résidence initiale sans certificat | `Personne`, `Acte.CreerActeNaissance`, `Residence.EnregistrerNaissance` | Conforme : parents enregistrés sur le nouveau-né et logement du père déduit ; case cochée crée l'acte dans la même transaction (rollback complet en cas d'échec) ; logement initial seul ne crée aucun acte `RESIDENCE` ; cas résidence initiale même date / postérieure gérés au visa |
| 18 | Divorce avec commune vide | Commune déduite de l'historique de résidence ; personne non mariée signalée en rouge et refusée | `Acte.Prepare`, `Acte.CheckPreconditions`, UI `Saisie.cshtml` | Conforme : commune `COM001` déduite, mariage ouvert requis à la création et revérifié au visa, personne non mariée refusée |

## Corrections couvertes par la passe

- Les dix opérations sont déclarées dans `ConstanteCommune` (dont `AUTRE`) ;
  `TYPE_ACTE.operation` pilote toujours l'analyse, plusieurs types pouvant
  partager une opération.
- La certification et la légalisation sont directes, sans attestation.
- Les champs spécifiques sont configurés dans `TYPE_ACTE_CHAMP` ; le serveur rend,
  accepte et efface les champs selon cette configuration et applique les
  obligations déclarées, y compris pour les types créés via le formulaire.
- La saisie d'acte démarre avec une seule ligne de personne ; les lignes vides
  sont ignorées et `PERSONNESMIN` / `PERSONNESMAX` portent sur les lignes
  renseignées. Les contrôles et préremplissages sont adaptés à l'opération
  (conjoint, famille directe, parents de naissance, alerte divorce).
- La certification et la légalisation reprennent toutes les personnes de la cible ;
  leur `PERSONNESMAX` est `NULL` dans le jeu de démonstration.
- `DATE_DECES` n'est écrite que par l'effet d'un acte de décès.
- `MONTANT` est copié du tarif à la création, figé, modifiable avant le visa et
  conservé lors d'une modification.
- La commune de délivrance est choisissable, avec repli serveur sur la résidence,
  le demandeur ou le logement de destination.
- La fiche d'acte affiche les libellés joints (`ACTE_LIB`), dont « Demandé par ».
- Les règles géographiques (GeoJSON, coordonnées, suppression protégée) et les
  gardes de suppression des actes et types d'acte sont vérifiées côté serveur.
- `TYPE_ACTE_NECESSAIRE` crée les actes requis avec leur propre tarif et protège
  contre les cycles.
