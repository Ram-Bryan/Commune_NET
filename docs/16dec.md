Situation actuelle
Les corrections de l’audit sont implémentées et le build passe :

dotnet build Commune.sln -v q → 0 warning, 0 error
node --check src/Commune.War/wwwroot/js/site.js → OK
git diff --check → OK
Aucun commit effectué : toutes les modifications sont encore dans le working tree.
Oracle était finalement disponible : la migration data/6-migration-certification.sql a été appliquée à la base locale (CERTIFICATION et LEGALISATION ont maintenant PERSONNESMAX = NULL).

L’application de test a été arrêtée. Les données de test créées pendant les vérifications ont été supprimées.

Corrections en place
Personnes
DATE_DECES masquée dans le formulaire et protégée côté serveur.
Seul l’effet d’un acte de décès peut l’écrire.
Résidence initiale facultative ajoutée à la création : logement + date de début.
Actes
Montant copié du tarif à la création, modifiable avant visa, conservé en modification, négatif refusé.
Commune de délivrance saisissable avec autocomplétion, repli serveur sur résidence / demandeur / logement de destination.
Certification/légalisation : personnes héritées de la cible, maximum ignoré pour ce groupe.
Avertissement de visa propagé à la fiche, notamment pour une naissance sans logement.
Certification d’un acte visé acceptée ; certification d’une certification refusée.
Suppression d’une commune référencée par un acte refusée.
Mise à jour des TypeActe désormais validée.
Fiche acte
Lecture via ACTE_LIB, affichage des libellés joints : type, commune, « Demandé par », état.
Identifiants techniques bruts masqués.
Affichage des avertissements via TempData.
Carte
ficheLogement / fichePersonne chargent aussi /geo/communes et mettent en évidence la commune et le fokontany.
Ancien code mort window.acteSaisie supprimé.
Données / documentation
Seed corrigé.
Migration SQL ajoutée.
Commentaire sur l’absence de contrainte JSON Oracle 11g.
docs/recette.md créé.
Vérifications déjà effectuées sur Oracle
Création d’une personne avec résidence initiale → résidence bien créée.
Création d’un acte avec montant personnalisé → montant conservé.
Modification d’un acte → montant posté conservé, commune choisie conservée.
Montant négatif → refusé.
Certification d’un mariage avec 2 personnes → acceptée, 2 personnes héritées, montant 3 000 Ar.
Certification d’une certification → refusée.
Certification sans attestation → refusée.
Suppression d’un acte visé → refusée.
Tentative de modification de DATE_DECES → date conservée.
Visa d’une naissance sans logement → avertissement affiché sur la fiche.
Cartes personne/logement → requêtes /geo/communes, /geo/fokontany, /geo/logements OK, aucune erreur console.
Prochains pas
Mettre à jour docs/recette.md pour indiquer les scénarios réellement rejoués et laisser « À rejouer » pour les autres.
Éventuellement masquer les champs techniques vides de la fiche acte (IDLOGEMENT, IDACTEPRECEDENT, IDUSER) pour finir le nettoyage visuel.
Relire le diff complet.
Committer les modifications.
Si besoin, redémarrer l’application et rejouer les scénarios restants : mariage d’une personne déjà mariée, déménagement d’une personne étrangère au groupe, renouvellement CIN, etc.