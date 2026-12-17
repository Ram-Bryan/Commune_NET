# Projet COMMUNE : gestion de l'état civil et des résidents d'une commune

Ce document est la spécification complète du projet. Il est destiné à être implémenté en une seule passe. Les
conventions du framework maison (APJ, porté en C#) sont décrites dans une documentation distincte, qui **prévaut**
sur le résumé du §2 en cas de divergence de noms ou de signatures.

---

## 1. Résumé et objectifs

Une commune de Madagascar est découpée en **fokontany**, qui contiennent des **logements**, qui abritent des
**personnes**. L'application est un **back-office pur** : un agent de la commune enregistre les personnes, délivre
des actes administratifs payants, et consulte l'historique de chaque personne.

**Objectifs attendus :**

1. Gérer la hiérarchie géographique : commune → fokontany → logement → personnes.
2. Gérer les personnes et leur historique de résidence (chaque déménagement est conservé).
3. Délivrer les types d'actes payants (§4 ; dix types de démonstration, dont `AUTRE`). Un acte est créé, puis
   **visé** ; ses effets sur les données s'appliquent uniquement au visa, dans une seule transaction.
4. Afficher une **fiche personne** complète : résidence actuelle avec carte, historique des actes, historique des
   demandes, historique des logements, famille (conjoint et enfants).
5. Afficher une **carte** des communes et fokontany avec surlignage au survol et au clic.
6. Fournir un **tableau de bord** : recettes entre deux dates et classement des communes par recettes.

**Hors périmètre (ne pas implémenter) :** plusieurs profils d'utilisateurs ou circuit d'approbation, impression
PDF des actes, numéro officiel d'acte, `SDO_GEOMETRY`, annulation d'un acte déjà visé, déménagement vers une commune absente de la base.

**Glossaire :** *fokontany* = plus petite division administrative. *Mpivady sy zanaka ihany no gerena* = seuls le
conjoint et les enfants sont considérés comme famille rattachée. *Trano nipetrahany* = logements habités (historique
de résidence).

---

## 2. Technologies et framework

| Élément | Choix |
|---|---|
| Plateforme | .NET 10 (LTS), ASP.NET Core **Razor Pages**, serveur Kestrel, développement sous Ubuntu |
| Base de données | Oracle (conteneur Docker), accès direct via `Oracle.ManagedDataAccess.Core`, **requêtes paramétrées** uniquement |
| Carte | **Leaflet 1.9.4**, servi localement depuis `wwwroot/lib/leaflet/` (aucun CDN) |
| Fond de carte | Tuiles OpenStreetMap chargées **en ligne par le JavaScript** (attribution obligatoire) |
| Géométries | GeoJSON stocké en texte (colonne `CLOB`) ; coordonnées des logements en `LONGITUDE` / `LATITUDE` |
| Front | HTML généré par le framework + JavaScript simple. Aucun framework JavaScript |

**Installation de Leaflet** (à exécuter à la racine du projet web) :

```bash
V=1.9.4; D=wwwroot/lib/leaflet; mkdir -p $D/images
wget -P $D https://unpkg.com/leaflet@$V/dist/leaflet.js https://unpkg.com/leaflet@$V/dist/leaflet.css
wget -P $D/images https://unpkg.com/leaflet@$V/dist/images/{marker-icon.png,marker-icon-2x.png,marker-shadow.png,layers.png,layers-2x.png}
```

**Le framework APJ en quelques points** (nom d'origine en Java, à adapter à la version C#) :

1. **Base** : chaque table a une clé primaire `ID` texte, générée par une fonction de séquence `getseq_<table>`.
   Les séquences sont créées par l'utilisateur, pas par ce projet.
2. **Modèle** : une classe par table, qui étend `ClassMAPTable` (ou `ClassEtat` / `ClassMere` / `ClassFille`).
   Le mapping colonne ↔ propriété se fait par réflexion, sans tenir compte de la casse. Chaque classe déclare
   `setNomTable`, `getTuppleID`, `getAttributIDName`, et `construirePK` (`preparePk(prefixe, sequence)` puis `makePK`).
3. **États** : les classes `ClassEtat` / `ClassMere` portent une colonne `ETAT`. Les valeurs sont celles des
   constantes du framework (créé, validé = 11). Le **Viser** fait passer un objet à l'état validé.
4. **Règles métier** : dans le code des classes, jamais dans le SQL. `createObject(u, c)` est surchargé pour les
   contrôles de création ; le point d'extension de validation sert aux effets du visa.
5. **Mère-fille** : `ClassMere` déclare sa classe fille et la colonne de liaison, `ClassFille` sa classe mère.
6. **Affichage** : des classes `…Lib` lisent des **vues** `_LIB` (libellés joints) pour les listes et les fiches ;
   `PageInsert`, `PageUpdate`, `PageInsertMultiple`, `PageConsulte` génèrent le HTML ; `Champ` règle libellé,
   visibilité, valeur par défaut, lecture seule et autocomplétion ; `TypeObjet` + `Liste` fournissent les listes de
   référence (tables `ID, VAL, DESCE`).
7. **Écriture** : les formulaires postent vers une page générique, avec les paramètres `acte`
   (insert / update / delete / valider), `classe` et `bute` (page de redirection).
8. **Limite** : le framework ne lit pas les colonnes `CLOB`. Les colonnes `GEOJSON` ne sont **jamais** déclarées
   dans les classes modèle ; elles sont lues et écrites par du code dédié (§6).

---

## 3. Modèle de données

Le script de création complet est fourni à part (`schema.sql`, non repris ici). Voici l'essentiel et les tables
ambiguës.

```
COMMUNE 1─n FOKONTANY 1─n LOGEMENT 1─n RESIDENCE n─1 PERSONNE
PERSONNE 1─n ACTE_PERSONNE n─1 ACTE n─1 TYPE_ACTE        ACTE.ID_DEMANDEUR → PERSONNE
MARIAGE : deux PERSONNE         ACTE.ID_COMMUNE → COMMUNE (commune qui délivre)
```

**PERSONNE** : seule source de la date de naissance, du lieu, du sexe, des parents (`ID_PERE`, `ID_MERE`, nullables)
et de `DATE_DECES`. Il n'y a **pas de logement dans cette table** : il se déduit de `RESIDENCE`.

**RESIDENCE** : historique des logements avec `DATE_FIN` nullable. La résidence actuelle est celle dont
`DATE_FIN IS NULL`. Lorsqu'une nouvelle résidence est créée, l'ancienne est fermée à la `DATE_DEBUT` de la
nouvelle et la nouvelle reste ouverte (`DATE_FIN = NULL`). `ID_ACTE_DEBUT` (nullable) est l'acte qui a ouvert cette
résidence. `UNIQUE (ID_PERSONNE, DATE_DEBUT)`.

**MARIAGE** : en cours tant que `ID_ACTE_FIN` est vide ; ce champ référence l'acte de divorce ou de décès qui l'a
terminé. `ID_ACTE_DEBUT` référence l'acte de mariage. Un seul mariage ouvert par personne.

**TYPE_ACTE** : `ID` est le code stable et `OPERATION` référence l'une des dix valeurs de `OperationActe`
(dont `AUTRE`).
Plusieurs types d'acte peuvent partager la même opération métier : leur code, leur nom, leur tarif et leurs champs
spécifiques restent distincts. `PRIX` est le tarif courant ; `DUREEVALIDITEMOIS`, `AGEMINIMUM` et `PERSONNESMAX` sont facultatives.
`PERSONNESMIN` et `PERSONNESMAX` s'appliquent aux lignes effectivement renseignées du formulaire de saisie.
`CIBLEPOSSIBLE` autorise un acte à viser une cible (certification, légalisation) et pilote les boutons de cible
de la fiche d'acte.
`TYPE_ACTE_CHAMP` porte les champs spécifiques d'un type (`NOMCHAMP`, `OBLIGATOIRE` 0/1) : le serveur s'en sert
pour n'afficher, n'accepter et n'effacer que les champs configurés ; les valeurs autorisées de `NOMCHAMP` sont
`DATE_EVENEMENT`, `ID_LOGEMENT`, `ID_ACTE_PRECEDENT`, `ID_ACTE_CIBLE` et `DESIGNATION`. La table a sa séquence
`SEQ_TYPE_ACTE_CHAMP` et ses clés `TAC…`.
`TYPE_ACTE_NECESSAIRE` (documents requis pour un acte) reste **vide** au MVP, mais le mécanisme est prévu (§5.9).
Les données de référence (libellés, types, sexes) sont sans accents.

**ACTE** : **une seule table pour tous les types d'actes.** Colonnes utilisées selon le type :

| Colonne | Rôle | Utilisée par |
|---|---|---|
| `ID_TYPE_ACTE`, `ID_COMMUNE`, `ID_DEMANDEUR`, `DATE_ACTE`, `MONTANT`, `ETAT` | communes à tous | tous |
| `MONTANT` | **prix figé** copié de `TYPE_ACTE.PRIX` à la création (modifiable avant le visa, 0 = gratuit) | tous |
| `DATE_EVENEMENT` | date du fait. Vide, elle vaut `DATE_ACTE` | **obligatoire** pour `DECES` ; facultative pour mariage, divorce, déménagement |
| `ID_LOGEMENT` | logement de destination | **obligatoire** pour `DEMENAGEMENT` ; facultatif pour `NAISSANCE` |
| `DATE_EXPIRATION` | fin de validité | `CIN` (calculée avec `DUREEVALIDITEMOIS`) |
| `ID_ACTE_PRECEDENT` | chaîne de renouvellement | `CIN` (renouvellement, duplicata) |
| `ID_ACTE_CIBLE` | acte visé par une certification ou légalisation | types où `TYPE_ACTE.CIBLEPOSSIBLE = 1` |
| `DESIGNATION` | texte alternatif décrivant le document concerné | cible facultative si une désignation est fournie |

La certification et la légalisation sont des actes directs : aucune attestation n'est demandée ni enregistrée.
La vue `ACTE_STATUT` agrège les actes visés par acte cible et type.

**ACTE_PERSONNE** : les personnes concernées par l'acte (titulaire, époux, défunt, nouveau-né, personnes qui
déménagent, signataire…). Il n'y a **pas de colonne de rôle** : le rôle découle du type d'acte.
Le **demandeur** est distinct et reste dans `ACTE.ID_DEMANDEUR` : il peut être une autre personne que le titulaire.

**Clés et états :** préfixes de clés suggérés (à aligner sur les séquences créées) : `COM`, `FOK`, `LOG`, `PER`,
`ACT`, `APE`, `RES`, `MAR`. `ETAT` : créé = constante du framework, validé = 11.

### Vues à créer (jointures et agrégats simples, aucune logique métier)

```sql
CREATE OR REPLACE VIEW RESIDENCE_ACTUELLE AS
SELECT r.* FROM RESIDENCE r
JOIN PERSONNE p ON p.ID = r.ID_PERSONNE AND p.DATE_DECES IS NULL
WHERE NOT EXISTS (SELECT 1 FROM RESIDENCE r2 WHERE r2.ID_PERSONNE = r.ID_PERSONNE
  AND (r2.DATE_DEBUT > r.DATE_DEBUT OR (r2.DATE_DEBUT = r.DATE_DEBUT AND r2.ID > r.ID)));

CREATE OR REPLACE VIEW PERSONNE_LIB AS
SELECT p.ID, p.NOM, p.PRENOM, p.NOM || ' ' || p.PRENOM AS NOMCOMPLET, p.ID_SEXE, s.LIBELLE AS SEXELIB,
       p.DATE_NAISSANCE, p.LIEU_NAISSANCE, p.ID_PERE, p.ID_MERE, p.DATE_DECES,
       CASE WHEN p.DATE_DECES IS NULL THEN 'Vivant' ELSE 'Decede' END AS STATUTLIB,
       r.ID_LOGEMENT, l.NOM AS LOGEMENTLIB, l.ID_FOKONTANY, f.NOM AS FOKONTANYLIB,
       f.ID_COMMUNE, c.NOM AS COMMUNELIB
FROM PERSONNE p JOIN SEXE s ON s.ID = p.ID_SEXE
LEFT JOIN RESIDENCE_ACTUELLE r ON r.ID_PERSONNE = p.ID
LEFT JOIN LOGEMENT l ON l.ID = r.ID_LOGEMENT
LEFT JOIN FOKONTANY f ON f.ID = l.ID_FOKONTANY
LEFT JOIN COMMUNE c ON c.ID = f.ID_COMMUNE;

CREATE OR REPLACE VIEW ACTE_LIB AS
SELECT a.*, t.NOM AS TYPEACTELIB, c.NOM AS COMMUNELIB, d.NOM || ' ' || d.PRENOM AS DEMANDEURLIB
FROM ACTE a JOIN TYPE_ACTE t ON t.ID = a.ID_TYPE_ACTE
JOIN COMMUNE c ON c.ID = a.ID_COMMUNE JOIN PERSONNE d ON d.ID = a.ID_DEMANDEUR;

CREATE OR REPLACE VIEW RECETTE_ACTE AS
SELECT a.ID_COMMUNE, c.NOM AS COMMUNELIB, a.ID_TYPE_ACTE, TRUNC(a.DATE_ACTE) AS JOUR,
       COUNT(*) AS NB, SUM(a.MONTANT) AS MONTANT
FROM ACTE a JOIN COMMUNE c ON c.ID = a.ID_COMMUNE
WHERE a.ETAT = 11
GROUP BY a.ID_COMMUNE, c.NOM, a.ID_TYPE_ACTE, TRUNC(a.DATE_ACTE);
```

Créer aussi `COMMUNE_LIB`, `FOKONTANY_LIB` (avec le nom de la commune) et `LOGEMENT_LIB` (avec fokontany et commune),
**sans la colonne `GEOJSON`**, et la colonne de libellé d'état (`ETATLIB`) sur les vues `ACTE_LIB` selon la
convention des autres vues `_LIB` du framework. Pour un défunt, `PERSONNE_LIB` n'a pas de logement
(`RESIDENCE_ACTUELLE` exclut les décédés) : la fiche affiche alors sa dernière ligne de `RESIDENCE`.

---

## 4. Règles transversales

- **Création d'un acte** : INSERT `ACTE` (état créé, `MONTANT` = `TYPE_ACTE.PRIX`) + INSERT `ACTE_PERSONNE`
  (une ligne par personne concernée). **Aucun effet** sur `PERSONNE`, `RESIDENCE` ni `MARIAGE`.
- **Visa** : dans **une seule transaction** (connexion unique, autocommit désactivé, commit ou rollback complet) :
  (1) relire l'acte en le verrouillant (`SELECT … FOR UPDATE`) et vérifier qu'il est toujours à l'état créé ;
  (2) **revérifier toutes les préconditions** du type d'acte (la base a pu changer depuis la création) ;
  (3) appliquer les effets du §5 ; (4) passer `ETAT` à validé. Toute erreur annule tout.
- **Modification** : seulement à l'état créé. `UPDATE ACTE` ; pour les personnes concernées, `DELETE ACTE_PERSONNE`
  de l'acte puis INSERT des nouvelles lignes.
- **Suppression** : seulement à l'état créé. `DELETE ACTE_PERSONNE` de l'acte, puis `DELETE ACTE`.
- **Acte visé** : définitif. Ni modifiable, ni supprimable, ni annulable (surcharger `annulerVisa` pour refuser).
- **Demandeur** : toujours une `PERSONNE` enregistrée, qui peut ne pas résider dans la commune ni être le titulaire.
  Création rapide possible depuis la saisie (fenêtre d'ajout du framework).
- **Personne décédée** : aucun nouvel acte ne peut la concerner, sauf les actes de décès et de divorce déjà en cours.
- **Constantes** (une classe dédiée) : `AGE_MINIMUM_MARIAGE = 18`, `AGE_MINIMUM_CIN = 18` (valeurs à confirmer).

---

## 5. Transactions par fonctionnalité

### 5.1 Enregistrement d'une personne (hors acte)
- **Création** : INSERT `PERSONNE`. Option « reprise de données » : INSERT `RESIDENCE` (logement choisi, date de début
  choisie, `ID_ACTE_DEBUT` vide) ; ce choix ne crée jamais de certificat de résidence.
  Case facultative « Voulez-vous directement créer son acte de naissance » : si elle est cochée, l'acte de naissance
  est créé dans la **même transaction** que la personne et sa résidence initiale (un échec annule l'ensemble) ;
  sinon l'acte est créé ultérieurement depuis la saisie d'acte.
- **Modification** : UPDATE `PERSONNE`. `DATE_DECES` n'est jamais modifiable à la main (uniquement par un acte de décès).
- **Suppression** : DELETE `PERSONNE` seulement si aucune table ne la référence (acte, résidence, mariage, parent) ;
  sinon message clair (ne pas laisser remonter l'erreur Oracle brute).

### 5.2 Naissance
- **Préalable** : la `PERSONNE` du nouveau-né est déjà créée (avec père et mère si connus). `ACTE_PERSONNE` = [nouveau-né].
  La saisie d'un acte de naissance propose les listes déroulantes « Père » et « Mère » (personnes vivantes) et
  enregistre les parents choisis sur le nouveau-né avant les contrôles. Le logement est déduit en priorité de la
  résidence actuelle du père, puis de celle de la mère, lorsque le champ logement reste vide.
- **Préconditions au visa** : le nouveau-né n'a aucun autre acte de naissance visé ; les parents indiqués sont
  distincts, nés avant l'enfant, et la mère est vivante à la naissance.
- **Effets** : INSERT `RESIDENCE` (nouveau-né, logement = `ACTE.ID_LOGEMENT`, sinon la résidence actuelle du père,
  sinon celle de la mère, sinon celle du nouveau-né ; `DATE_DEBUT` = date de naissance ; `ID_ACTE_DEBUT` = l'acte).
  Aucun logement trouvé : pas de résidence créée, avertissement affiché.

### 5.3 Décès
- **Saisie** : `DATE_EVENEMENT` obligatoire. `ACTE_PERSONNE` = [défunt].
- **Préconditions** : le défunt est vivant ; `DATE_EVENEMENT` ≥ date de naissance et ≤ `DATE_ACTE`.
- **Effets** : UPDATE `PERSONNE` SET `DATE_DECES` = `DATE_EVENEMENT` ; UPDATE `MARIAGE` SET `ID_ACTE_FIN` = l'acte,
  pour le mariage ouvert du défunt s'il existe. Les résidences ne changent pas (la vue `RESIDENCE_ACTUELLE`
  exclut les décédés).

### 5.4 Mariage
- **Saisie** : `ACTE_PERSONNE` = exactement 2 personnes ; la commune du mariage doit être choisie explicitement.
- **Préconditions** : les deux sont vivantes et distinctes ; aucune n'a de mariage ouvert (vérifier les **deux**
  colonnes `ID_CONJOINT1` et `ID_CONJOINT2`) ; âge ≥ `AGE_MINIMUM_MARIAGE` ; ni parent ni enfant l'une de l'autre ;
  **au moins une** des deux a une résidence actuelle dans la commune de l'acte
  (`RESIDENCE_ACTUELLE` → logement → fokontany → `ID_COMMUNE` = `ACTE.ID_COMMUNE`).
- **Effets** : INSERT `MARIAGE` (conjoint 1, conjoint 2, `DATE_DEBUT` = date de l'événement, `ID_ACTE_DEBUT` = l'acte,
  `ID_ACTE_FIN` vide). Le mariage ne modifie aucune résidence.
- **Époux venu de l'extérieur** : créer d'abord la personne avec le CRUD Personne, puis la sélectionner comme
  deuxième ligne `ACTE_PERSONNE`. La saisie d'acte ne crée pas de personne. Si un seul époux réside dans la commune
  choisie, sélectionner le logement de destination de l'époux extérieur : la création du brouillon de mariage crée
  aussi, dans la même transaction, un brouillon d'acte `DEMENAGEMENT` pour cet époux. Les deux actes sont visés
  séparément ; la résidence ne change qu'au visa du déménagement. Le logement choisi doit appartenir à la commune
  du mariage. Si les deux époux y résident déjà, aucun acte de déménagement supplémentaire n'est créé.

### 5.5 Divorce
- **Saisie** : `ACTE_PERSONNE` = les deux époux.
- **Préconditions** : un `MARIAGE` ouvert existe entre exactement ces deux personnes.
- **Effets** : UPDATE `MARIAGE` SET `ID_ACTE_FIN` = l'acte. Les résidences ne changent pas.

### 5.6 Déménagement (payant)
- **Saisie** : `ACTE.ID_LOGEMENT` = destination (obligatoire). `ACTE_PERSONNE` = les personnes qui déménagent (1 à n).
  L'interface propose, pour la personne choisie, sa **famille directe** (conjoint en mariage ouvert, enfants, père et
  mère) vivante et résidant dans le même logement ; aucune famille étendue (oncles, etc.) n'est proposée, et
  l'utilisateur peut retirer des lignes. On peut déplacer toute la famille ou un seul membre.
- **Règle « mpivady sy zanaka ihany »** : les personnes déplacées forment un groupe **relié** par des liens de
  mariage ouvert ou de filiation (`ID_PERE` / `ID_MERE`) ; une personne isolée de la famille est refusée.
- **Préconditions** : toutes vivantes ; le logement de destination existe et diffère de leur logement actuel ; la
  date de début est **strictement postérieure** à la dernière `DATE_DEBUT` de chacune.
- **Effets** : pour chaque personne, fermer la résidence ouverte à la date d'effet puis INSERT `RESIDENCE`
  (destination, `DATE_DEBUT` = `DATE_EVENEMENT` ou `DATE_ACTE`, `DATE_FIN` vide, `ID_ACTE_DEBUT` = l'acte).
- **Type de déménagement** : **déduit, jamais stocké**, en comparant le logement précédent et la destination :
  interne au fokontany / entre fokontany / entre communes / arrivée (aucune résidence précédente). Pour une
  arrivée, la provenance n'existe nulle part et n'est pas demandée.

### 5.7 Certificat de résidence (type `RESIDENCE`)
- **Préconditions** : le titulaire est vivant et a une résidence actuelle.
- **Effets** : aucun sur les données. Le contenu du document est lu depuis `RESIDENCE_ACTUELLE` à la date de l'acte.

### 5.8 Certification, légalisation, CIN
- **Certification / légalisation** : les types concernés sont lus depuis `TYPE_ACTE` (`CIBLEPOSSIBLE = 1`), sans
  nom de type codé en dur dans les pages. Exiger `ID_ACTE_CIBLE` ou `DESIGNATION`. Une cible doit exister, être
  visée et ne pas être elle-même une certification ou une légalisation. Aucune attestation n'est demandée. Le
  nouvel acte reprend le demandeur, la commune, la date appropriée et les personnes de la cible. Aucun effet sur
  les données métier.
- **CIN** : `ACTE_PERSONNE` = le titulaire ; il est vivant, d'âge ≥ `AGE_MINIMUM_CIN`, sans autre demande de CIN à
  l'état créé. S'il a déjà un CIN visé, la demande est un **renouvellement ou un duplicata** : `ID_ACTE_PRECEDENT` =
  son dernier CIN visé (prérempli). `DATE_EXPIRATION` = `DATE_ACTE` + `DUREEVALIDITEMOIS`, si la durée est définie.
  Un acte est « remplacé » quand un autre acte le référence par `ID_ACTE_PRECEDENT` (aucun état supplémentaire).
  Aucun autre effet sur les données.
- **Autres types (`AUTRE`)** : opération sans effet métier générique au visa ; l'acte reste soumis aux règles
  communes (personnes concernées, champs configurés dans `TYPE_ACTE_CHAMP`, demandeur, commune, montant et visa).

### 5.9 Documents nécessaires (mécanisme prévu, table vide au MVP)
À la création d'un acte de type X, lire `TYPE_ACTE_NECESSAIRE` : pour chaque type requis, créer automatiquement un
acte à l'état créé (même demandeur, mêmes personnes, même date). Garde-fou contre les cycles (A exige B qui exige A).
Au MVP, la table est vide, donc ce chemin ne fait rien, mais il doit exister.

### 5.10 Géographie (CRUD)
- **COMMUNE, FOKONTANY, LOGEMENT** : création, modification, suppression. Suppression refusée avec message clair si
  l'élément est référencé (fokontany d'une commune, logement d'un fokontany, résidence d'un logement, acte).
- `LOGEMENT.LONGITUDE` et `LATITUDE` sont des nombres (WGS84) ; les `CHECK` du schéma contrôlent les bornes.
- `COMMUNE.GEOJSON` et `FOKONTANY.GEOJSON` : voir §6.

---

## 6. Partie géographique

- **Stockage** : `COMMUNE.GEOJSON` et `FOKONTANY.GEOJSON` contiennent **la géométrie seule** (`Polygon` ou
  `MultiPolygon`), sans propriétés. Coordonnées en **[longitude, latitude]** ; anneau fermé (dernier point = premier).
  Oracle 11g ne disposant pas de type/contrainte JSON, la syntaxe et les bornes sont validées côté serveur par
  `commune.GeoJson.Validate` avant écriture. Colonnes facultatives : sans polygone, l'élément s'affiche sans limite.
- **Accès** : la lecture et l'écriture de ces colonnes passent par du code dédié (commande Oracle paramétrée), jamais
  par le mapping générique. Les classes modèle ne les déclarent pas ; les listes et fiches utilisent les vues
  `_LIB` sans `GEOJSON`.
- **Service d'export** : trois adresses renvoient du GeoJSON (`FeatureCollection`) construit côté serveur avec
  `System.Text.Json` : `/geo/communes`, `/geo/fokontany?idCommune=…`, `/geo/logements?idFokontany=…`. Chaque entité
  devient une `Feature` dont la géométrie est lue en base et dont les **propriétés sont ajoutées à la volée**
  (`{ id, nom }`) pour relier le polygone à l'enregistrement. Les logements sont des `Point` construits depuis
  `LONGITUDE` et `LATITUDE`.
- **Page carte** : Leaflet local ; fond OpenStreetMap chargé en ligne
  (`https://tile.openstreetmap.org/{z}/{x}/{y}.png`, avec la mention « © OpenStreetMap contributors »).
  Les communes s'affichent d'abord ; un clic charge et affiche ses fokontany. **Surlignage simple** : un style fixe
  défini dans le JavaScript (aucune couleur en base), appliqué au survol et au clic, avec une fenêtre contextuelle
  affichant le nom. Attention à l'ordre des coordonnées : GeoJSON est `[longitude, latitude]`, un marqueur Leaflet
  attend `[latitude, longitude]` (Leaflet inverse automatiquement pour `L.geoJSON`, mais pas pour `L.marker`).
- **Fiche personne** : carte du logement actuel (marqueur) avec son fokontany et sa commune surlignés.
- **Repli** : si un polygone manque, ne rien dessiner pour cet élément sans planter la page.
- **Données de démonstration** : polygones **écrits à la main** (rectangles simples) pour 2 communes et leurs
  fokontany, avec des logements dont les coordonnées tombent dans ces rectangles.

---

## 7. Écrans

| Écran | Contenu |
|---|---|
| CRUD géographie | liste, saisie, fiche pour commune, fokontany, logement |
| CRUD type d'acte | liste, saisie et fiche ; création d'un nouveau type avec choix de l'opération métier et configuration des champs spécifiques (`TYPE_ACTE_CHAMP`, obligatoires ou facultatifs) |
| CRUD personne | liste filtrable, saisie (avec demandeur rapide, résidence initiale facultative et case « Voulez-vous directement créer son acte de naissance »), fiche |
| Saisie d'acte | choix du type, personnes concernées par listes déroulantes du framework (une ligne vide au départ, lignes vides ignorées), champs communs et champs spécifiques configurés dans `TYPE_ACTE_CHAMP` ; le serveur rend, accepte et efface les champs spécifiques selon la configuration. Comportement adapté à l'opération : préremplissage du conjoint pour mariage/divorce, contrôle visuel du divorce (personne non mariée signalée en rouge), famille directe pour déménagement, listes père/mère pour naissance |
| Fiche d'acte | détails, personnes concernées, boutons Modifier, Supprimer et **Viser** (seulement à l'état créé) |
| **Fiche personne** | résidence actuelle + carte ; **historique des actes** (actes où elle est concernée) ; **historique des demandes** (actes dont elle est demandeur) ; **historique des logements** (`RESIDENCE` par `DATE_DEBUT` décroissante) ; famille : conjoint actuel (mariage ouvert) et enfants (`ID_PERE` / `ID_MERE`) |
| Carte | §6 |
| Tableau de bord | recettes entre deux dates (total, détail par jour, par type), classement des communes par recettes sur la période (somme de `RECETTE_ACTE` par commune, tri décroissant) |

**Cas à vérifier :** la personne A demande le CIN de la personne B. L'historique de A affiche la demande mais pas
le CIN ; l'historique de B affiche le CIN mais aucune demande ; l'acte de B indique « demandé par A ».

---

## 8. Données de démonstration et recette

**Référence à insérer :** 2 lignes dans `SEXE` ; 10 lignes dans `TYPE_ACTE`, dont `AUTRE` (prix de démonstration ;
durée de validité du CIN, par exemple 120 mois, à titre de démonstration).

**Jeu de test minimal :** 2 communes, 4 fokontany, 6 logements, une dizaine de personnes (un couple avec enfants,
une personne seule, une personne qui viendra de l'extérieur).

**Scénarios à faire passer** (chacun doit réussir ou être refusé comme indiqué) :
1. Naissance d'un enfant → résidence ouverte au logement du père (à défaut de la mère, sinon du logement actuel du nouveau-né).
2. Décès d'un époux → personne marquée décédée, mariage terminé, absence de la vue de résidence actuelle.
3. Mariage avec un époux extérieur → création transactionnelle de l'acte de mariage et de l'acte de déménagement ;
  le visa du mariage crée le mariage, et le visa du déménagement ouvre la résidence au logement choisi.
4. Déménagement de toute une famille, puis d'un seul enfant → l'historique des logements s'enrichit.
5. Déménagement d'une personne étrangère à la famille du groupe → **refusé**.
6. CIN, puis renouvellement → chaîne par `ID_ACTE_PRECEDENT`.
7. Certification ou légalisation sans cible ni désignation → **refusée** ; avec cible ou désignation → acceptée sans attestation.
8. Mariage d'une personne déjà mariée → **refusé**.
9. Suppression d'un acte visé → **refusée**.
10. Tableau de bord : les recettes ne comptent que les actes visés.
11. Certification d'un acte visé → **acceptée** ; certification d'un acte non visé → **refusée**.
12. Certification d'une certification ou légalisation → **refusée**.
13. Deux légalisations du même acte → **acceptées**, statut affiché avec `×2`.
14. Suppression d'un acte déjà visé ou utilisé comme cible → **refusée**.
15. Retrait d'une opération de `OperationActe` alors qu'elle reste en base → le démarrage échoue.
16. Acte de type `AUTRE` → création et visa acceptés sans effet métier générique.
17. Naissance avec père et mère et logement vide → le logement est déduit de la résidence du père ; la case de
    création directe depuis la fiche personne crée l'acte dans la même transaction, et la résidence initiale
    choisie ne produit aucun certificat de résidence.
18. Divorce avec commune vide → la commune est déduite de l'historique de résidence ; une personne non mariée est
    signalée en rouge et refusée.

---

## 9. Livrables attendus

Une solution .NET 10 qui démarre avec `dotnet run` : entités et classes `…Lib`, vues SQL du §3, service des règles
de chaque acte (§5), service d'export GeoJSON, pages Razor des écrans du §7, Leaflet local, jeu de données de
démonstration, et la liste des scénarios du §8 vérifiés. Aucune fonctionnalité hors §1 ne doit être ajoutée.

## 10. Hypothèses à confirmer

Les noms exacts de l'API du framework C# ; les âges minimums (mariage, CIN) ; les valeurs des constantes d'état
(créé, validé = 11) ; le mode de rattachement d'un agent à sa commune (sélecteur en session au MVP) ; le caractère
définitif d'un acte visé ; les prix et durées de validité de démonstration.