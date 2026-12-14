État actuel
Terminé et validé
Registre des 9 opérations dans ConstanteCommune (Operation, ParseOperation, stratégies, libellés, attestations).
TypeActe expose et valide toutes les colonnes de configuration ; VerifierRegistre au démarrage.
Acte : règles métier, certification/légalisation, visa transactionnel, garde-fous modification/suppression, MontantSaisi.
Fiche acte : affichage ACTE_STATUT (« Certifié ×1 », « Légalisé ×2 ») et boutons de certification/légalisation vers la saisie.
Saisie : formulaire complet, plus de masquage JS par type, indices de lignes corrigés, indices ids, préremplissage cible/demandeur/commune/date.
Contrôleurs génériques : apresTarif par réflexion, apresMultiple sans switch métier.
Build dotnet build Commune.sln : 0 warning, 0 error avant les dernières retouches.
Recette Oracle déjà exécutée avec succès
Démarrage de l’app OK (registre valide).
Certification d’un acte visé : OK.
Certification d’un acte non visé : refusée.
Certification d’une certification : refusée.
Attestation manquante : refusée.
Deux légalisations du même acte : acceptées, statut « Légalisé ×2 ».
Suppression/modification d’un acte visé : refusées.
Naissance, CIN avec renouvellement, mariage, décès, déménagement familial : visas OK.
Déménagement de personnes non reliées : refusé.
Mariage d’une personne déjà mariée : refusé.
Dernières retouches faites après le checkpoint
Saisie.cshtml : préremplissage des champs mère depuis la requête (idactecible, iddemandeur, idcommune, dateevenement) — sans cela la certification depuis la fiche était cassée.
Saisie.cshtml : montant prérempli avec le prix du type hors modification.
ConstanteCommune.ResumeSaisie : texte certification corrigé (plus de « personne vivante » obligatoire).
Acte.Prepare : ajout du fallback commune depuis le logement, utile pour une naissance ou une arrivée sans résidence connue.
Reste à faire
Recompiler : les dernières retouches (Acte.cs, Saisie.cshtml, ConstanteCommune.cs) n’ont pas encore été rebuildées.
Tester le démarrage après retrait d’une opération de OperationActe alors qu’elle reste en base (scénario §8.15) : pas encore exécuté.
Revalider la page de saisie après rebuild, surtout le montant prérempli et la certification depuis la fiche.
Éventuellement décider si la saisie doit utiliser insertsanscontrole pour éviter le message framework « Vous devez cocher » quand une cible est choisie manuellement sans personne cochée.
Nettoyer les données de recette créées : ACT000004, ACT000006, ACT000008, ACT000009, ACT000010 et effets associés (résidences, mariage MAR000001, décès PER012) sont maintenant en base.
L’application tourne encore en arrière-plan sur http://127.0.0.1:5099 (PID lié au dotnet run).
Aucun commit n’a été fait : toutes les modifications sont dans le working tree.
