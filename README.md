# Commune

Back-office de gestion de l'état civil et des résidents d'une commune (commune →
fokontany → logement → personne), construit avec le framework APJ porté en C#,
ASP.NET Core Razor Pages et Oracle.

La spécification complète se trouve dans [`docs/projet.md`](docs/projet.md).
Le guide pour ajouter un type d'acte et son métier se trouve dans [`docs/typeacte.md`](docs/typeacte.md).

## Prérequis

- .NET 10 (SDK `net10.0`)
- Oracle 11g (conteneur Docker), accessible en SQL*Net
- Leaflet 1.9.4 déjà présent dans `src/Commune.War/wwwroot/js/lib/leaflet/`
  (fichiers servis localement, aucune installation réseau au démarrage)

## Structure

- `src/ApjCore/` : framework APJ (entités, historique, utilitaires).
- `src/Commune.Ejb/` : entités métier et règles APJ dans `Models/`, accès base
  partagé dans `Data/`, utilisateurs et contrôles APJ dans `User/`.
- `src/Commune.War/` : application web Razor Pages (`Pages/`, `wwwroot/`).
- `data/1-init.sql` : création de l'utilisateur Oracle et de ses droits.
- `data/2-apj.sql` : schéma partagé du framework APJ.
- `data/4-schema.sql` : schéma du projet (tables, vues, séquences, fonctions), dont
  `TYPE_ACTE_CHAMP` et `DASHBOARD_LIB`.
- `data/5-seed.sql` : données de démonstration (sans accents) et menu dynamique APJ.
- `data/drop.sql` : suppression complète des objets du projet.

Les scripts SQL sont la source de vérité : toute évolution de structure ou de
données se fait directement dans `data/4-schema.sql` et `data/5-seed.sql`, sans
script de migration séparé.

## Base de données

Les scripts sont prévus pour Oracle 11g (pas de syntaxe 12c+).

1. Se connecter en administrateur et créer l'utilisateur :

   ```bash
  sqlplus sys/<motdepasse>@localhost:1521/EE.oracle.docker as sysdba @data/1-init.sql
   ```

2. Se connecter avec l'utilisateur applicatif (`commune` / `Commune123` par
   défaut) et exécuter, dans cet ordre :

   ```bash
  sqlplus commune/Commune123@localhost:1521/EE.oracle.docker @data/2-apj.sql
  sqlplus commune/Commune123@localhost:1521/EE.oracle.docker @data/4-schema.sql
  sqlplus commune/Commune123@localhost:1521/EE.oracle.docker @data/5-seed.sql
   ```

  `data/2-apj.sql` contient le schéma APJ partagé et `data/5-seed.sql` les données
  de démonstration. Les séquences sont créées par `data/4-schema.sql` ; les
   identifiants générés par l'application ont la forme `PRÉFIXE` + 6 chiffres
   (par exemple `ACT000001`).

Pour repartir de zéro, exécuter `data/drop.sql` puis rejouer les scripts.

## Configuration

L'application lit d'abord la variable d'environnement
`APJ_ORACLE_CONNECTION_STRING`, puis `ConnectionStrings:Oracle` dans
`appsettings.json`.

```bash
export APJ_ORACLE_CONNECTION_STRING='User Id=commune;Password=Commune123;Data Source=localhost:1521/EE.oracle.docker'
```

La valeur par défaut de `src/Commune.War/appsettings.json` cible le conteneur
local `localhost:1521/EE.oracle.docker`. Ne pas committer de identifiants
réels : préférer la variable d'environnement ou un
`appsettings.Development.json` non suivi par Git.

## Démarrage

```bash
dotnet restore Commune.sln
dotnet build Commune.sln
dotnet run --project src/Commune.War/Commune.War.csproj
```

L'application écoute ensuite sur l'URL indiquée par Kestrel (par défaut
`http://localhost:5000`). Se connecter avec le compte de démonstration fourni
par `data/2-apj.sql` :

- identifiant : `admin`
- mot de passe : `paop`

## Fonctionnalités

- Tableau de bord : recettes entre deux dates et classement des communes.
- Géographie : création, modification et suppression des communes, fokontany et
  logements, avec géométrie GeoJSON (CLOB) validée côté serveur et coordonnées.
- Types d'acte : CRUD et configuration des champs spécifiques par type dans
  `TYPE_ACTE_CHAMP` (obligatoires ou facultatifs).
- Personnes : liste filtrable, saisie (résidence initiale facultative et case
  « Voulez-vous directement créer son acte de naissance »), fiche complète
  (résidence actuelle et carte, historique des actes et demandes, historique des
  logements, famille).
- Actes : dix types de démonstration payants (dont `AUTRE`, sans effet métier
  générique), saisie adaptée à l'opération, création puis visa transactionnel
  (les effets sur les données ne s'appliquent qu'au visa), fiche et suppression
  tant que l'acte n'est pas visé. Les règles sont portées par les overrides APJ
  de `Acte`.
- Carte : communes et fokontany avec surlignage au survol et au clic, tuiles
  OpenStreetMap chargées en ligne avec attribution.
