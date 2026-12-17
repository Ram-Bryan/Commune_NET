# Ajouter un type d’acte et son métier

Ce guide explique comment ajouter une ligne de catalogue dans `TYPE_ACTE`, puis comment étendre le code lorsque cette ligne nécessite des règles ou des effets métier nouveaux.

## 1. Distinguer « type d’acte » et « opération métier »

Dans ce projet, ce sont deux niveaux différents :

- **Le type** est une ligne de `TYPE_ACTE` : code stable, nom affiché, tarif, âge/durée et limites de personnes.
- **L’opération** est le comportement partagé par un ou plusieurs types. Elle est définie par `OperationActe` et interprétée par `Acte`.

Exemples : deux types distincts peuvent avoir des prix ou des libellés différents tout en utilisant `operation = 'AUTRE'` ou la même opération métier. Ajouter seulement une variante de tarif/libellé/champs ne demande normalement **pas** de nouvelle opération C#.

À l’inverse, choisir une opération existante n’implémente pas une règle nouvelle. `AUTRE`, par exemple, a des contrôles génériques et aucun effet métier au visa.

## 2. Ajouter un type sans nouvelle règle métier

### Depuis l’application

Le CRUD est déjà disponible dans **Références → Types d’acte → Créer un type** :

1. Choisir un code stable unique, en majuscules, chiffres et `_` (par exemple `EXTRAIT_SPECIAL`). Il est limité à 30 caractères et ne devrait pas être renommé ensuite.
2. Saisir le nom, l’opération existante et le tarif.
3. Régler la durée de validité, le nombre min/max de personnes et l’âge minimum si nécessaire.
4. Cocher uniquement les champs spécifiques voulus et déclarer s’ils sont obligatoires.
5. Enregistrer et vérifier la fiche du type.

Le traitement utilise une transaction. Il enregistre le type puis synchronise `TYPE_ACTE_CHAMP` : les champs décochés sont supprimés et les champs cochés sont créés ou mis à jour. Voir [Saisie.cshtml](../src/Commune.War/Pages/TypeActes/Saisie.cshtml) et [apresSaisie.cshtml](../src/Commune.War/Pages/TypeActes/apresSaisie.cshtml).

### En SQL, pour les références/jeux de données

Le schéma est défini dans [4-schema.sql](../data/4-schema.sql), tandis que les références de démonstration sont dans [5-seed.sql](../data/5-seed.sql). Exemple de type sans effet métier particulier, avec logement obligatoire :

```sql
INSERT INTO TYPE_ACTE
  (id, nom, prix, dureevaliditemois, operation, personnesmin, personnesmax, ageminimum, ciblepossible)
VALUES
  ('EXTRAIT_SPECIAL', 'Extrait spécial', 4000, NULL, 'AUTRE', 1, 1, NULL, 0);

INSERT INTO TYPE_ACTE_CHAMP (id, idtypeacte, nomchamp, obligatoire)
VALUES ('TAC012', 'EXTRAIT_SPECIAL', 'idlogement', 1);
```

Les champs configurables autorisés actuellement sont :

| `nomchamp` | Utilisation typique |
|---|---|
| `dateevenement` | Date du fait / événement |
| `idlogement` | Logement concerné ou destination |
| `idacteprecedent` | Chaînage vers un acte antérieur |
| `idactecible` | Acte visé par certification/légalisation |
| `designation` | Désignation libre, notamment sans cible |

`TYPE_ACTE_CHAMP.id` est une clé texte. Pour un ajout aux seeds, attribuer un identifiant unique dans le jeu (ou utiliser la séquence/fonction prévue par le schéma lors d’une insertion applicative) ; ne pas réutiliser un code `TAC…` existant. Les scripts Oracle utilisent les noms de colonnes sans underscore.

Insérer les lignes nécessaires dans `5-seed.sql` à l’endroit de la section des types/champs, avant `COMMIT`. Cette modification est à faire en SQL source : une ligne créée manuellement dans une base locale ne sera pas reproduite après réinitialisation.

### Règles des champs spécifiques

La page de saisie d’acte lit `TYPE_ACTE_CHAMP` pour afficher les champs, et le serveur efface les valeurs qui ne sont pas configurées. Un champ affiché mais absent de cette table n’est donc pas un champ accepté. L’indicateur `obligatoire = 1` est vérifié côté serveur.

`idactecible` et `designation` ne peuvent être configurés que si `ciblepossible = 1`. Un type autorisant une cible doit avoir au moins l’un de ces deux champs configuré. La cible elle-même, si renseignée, doit être un acte visé et ne peut pas être une certification/légalisation.

## 3. Ajouter une nouvelle opération métier

Une opération nouvelle touche plusieurs couches ; l’ajouter seulement dans la base est insuffisant. La base et le code se valident mutuellement au démarrage.

### Étape A — préciser la règle avant le code

Définir explicitement :

- combien de personnes sont concernées et leurs rôles implicites ;
- quelles informations spécifiques sont requises ;
- les préconditions à contrôler à la création, puis à revérifier au visa ;
- les changements qui ne doivent arriver **qu’au visa** ;
- la transaction complète, y compris les tables concernées ;
- le comportement en modification/suppression d’un brouillon et le caractère définitif ou non du visa ;
- les avertissements ou données dérivées à afficher.

Préciser si l’opération peut être réutilisée par plusieurs codes de type. Les règles qui dépendent du type (tarif, âge, cardinalité, champs) devraient rester dans la configuration quand c’est suffisant, plutôt que d’être codées avec un `id` de type en dur.

### Étape B — déclarer l’opération dans le code

1. Ajouter la valeur dans [OperationActe.cs](../src/Commune.Ejb/Models/OperationActe.cs).
2. Si le libellé de l’opération est visible dans l’écran CRUD des types, ajouter son libellé dans [OperationActeChamp.cs](../src/Commune.War/OperationActeChamp.cs).
3. Ajouter une constante stable éventuelle dans [ConstanteCommune.cs](../src/Commune.Ejb/Models/ConstanteCommune.cs) si le code l’exige ou si plusieurs endroits doivent référencer ce type.
4. Vérifier les conversions enum/texte : `ConstanteCommune.ParseOperation()` et `ConstanteCommune.Operation()`.

`TypeActe.VerifierRegistre()` exige qu’au moins une ligne de `TYPE_ACTE` existe pour **chaque valeur de l’enum**. Comme il est appelé au démarrage dans [Program.cs](../src/Commune.War/Program.cs), ajouter l’enum sans référence en base empêche l’application de démarrer.

### Étape C — ajouter les règles dans `Acte`

Le point principal est [Acte.cs](../src/Commune.Ejb/Models/Acte.cs) :

- `CheckStructure()` : cardinalité métier stricte (par exemple exactement deux personnes) ;
- `Prepare()` : préparation/déduction des valeurs, commune, date, validation/effacement des champs selon `TYPE_ACTE_CHAMP` ;
- `CheckConditionalFields()` : obligations et contrôles génériques de champs ;
- `CheckPreconditions()` : préconditions métier ; ce contrôle est appelé lors de la création, de la modification et du visa ;
- `AppliquerEffets()` : effets à exécuter au visa seulement ;
- `controlerUpdate()` / `controlerDelete()` : protections propres au cycle de vie, si la nouvelle règle en demande.

Le visa doit garder le modèle existant : relire l’acte, le verrouiller (`FOR UPDATE`), vérifier qu’il est encore créé, revalider les préconditions, appliquer les effets puis changer l’état dans **la même transaction**. Ne pas appliquer les effets métier lors du simple INSERT.

Vérifier également les méthodes spécialisées déjà dépendantes d’opérations : par exemple création automatique de naissance, types requis, chaîne CIN, cible certification/légalisation, décès et mariage. L’ajout d’un enum peut devoir être pris en compte dans les règles transversales (personne décédée, cardinalité, cibles ou documents requis).

### Étape D — étendre l’interface seulement si nécessaire

La saisie générale est dans [Saisie.cshtml](../src/Commune.War/Pages/Actes/Saisie.cshtml). Elle utilise déjà les champs configurés pour les cinq champs connus et choisit quelques comportements UI selon `OperationActe` (naissance, décès, mariage, déménagement, divorce, etc.).

Si la nouvelle opération nécessite :

- un formulaire dédié ou des listes référentielles : modifier cette page ;
- une validation instantanée, un préremplissage ou une sélection de famille : modifier son script JavaScript ;
- une nouvelle API pour charger des données : ajouter une route dans [Program.cs](../src/Commune.War/Program.cs) ;
- un affichage spécifique de fiche : modifier [Fiche.cshtml](../src/Commune.War/Pages/Actes/Fiche.cshtml) et/ou ses partials ;
- des modèles de lecture : compléter les classes `…Lib` et vues SQL.

Les contrôleurs APJ ne sont généralement pas à modifier pour une opération métier ordinaire :

- [apresMultiple.cshtml](../src/Commune.War/Pages/apresMultiple.cshtml) construit l’acte mère/filles et appelle `IRequestModelCreator.CreateFromRequest()` pour `Acte` ;
- [apresTarif.cshtml](../src/Commune.War/Pages/apresTarif.cshtml) traite CRUD APJ mono-objet, visa, suppression et quelques actions dédiées comme certification/légalisation.

Ne pas dupliquer une règle métier dans ces contrôleurs : mettre les contrôles et les effets dans `Acte`, pour qu’ils soient également appliqués quand l’opération est déclenchée hors de l’écran normal.

### Étape E — schéma, seeds et vues

Si les champs existants dans `ACTE` et `TYPE_ACTE_CHAMP` suffisent, aucune colonne n’est nécessaire. Ajouter alors le code du type et ses champs dans `5-seed.sql`.

Si le métier requiert une nouvelle donnée persistée :

1. Modifier [4-schema.sql](../data/4-schema.sql) : colonne/table, contraintes, index et clés étrangères nécessaires.
2. Respecter Oracle 11g ; ne pas introduire de syntaxe JSON 12c+ ou de valeurs métier calculées par trigger.
3. Mettre à jour les `SELECT`/`INSERT`/`UPDATE` du code concerné. Le mapping APJ fait correspondre les propriétés aux colonnes ; les noms doivent être compatibles.
4. Mettre à jour les vues `_LIB` et classes de lecture lorsqu’elles exposent ces données.
5. Ajouter des données cohérentes dans `5-seed.sql` et le nettoyage requis dans `drop.sql` si un nouvel objet de schéma est introduit.
6. Mettre à jour les scripts depuis leurs sources versionnées ; ne pas compter sur une modification faite seulement dans Oracle.

La table `TYPE_ACTE_NECESSAIRE` peut créer des brouillons d’actes requis automatiquement. Le code détecte les cycles ; ajouter une relation dans cette table ne remplace pas l’implémentation du métier de l’acte requis.

## 4. Quand faut-il modifier `apresTarif` ?

En règle générale, **non** pour un nouveau type ou une nouvelle opération : `apresMultiple.cshtml` est le chemin principal de saisie d’un `Acte` mère avec `ActePersonne` filles, et `Acte` implémente `IRequestModelCreator`.

Modifier un contrôleur uniquement si le nouveau flux n’est pas un CRUD/visa normal ou si l’on ajoute une action HTTP dédiée qui ne peut pas être représentée par le formulaire APJ standard. Toute écriture de plusieurs objets doit utiliser la même connexion/transaction et annuler l’ensemble en cas d’erreur.

Attention : l’ajout d’une nouvelle **colonne `ACTE`** peut nécessiter de modifier le mapping/formulaire généré, les requêtes de lecture brutes comme `SqlSelectActe`, les vues et la fiche. Une colonne en base ne suffit pas pour qu’elle soit automatiquement correctement traitée partout.

## 5. Recette minimale après un changement

Pour chaque nouvelle opération, vérifier au minimum :

1. Le démarrage réussit et `VerifierRegistre()` trouve l’opération en base.
2. Le type apparaît dans le CRUD et la saisie ; tarif, bornes, âge et champs obligatoires sont conformes.
3. Une saisie incorrecte est refusée côté serveur, même si les contrôles JavaScript sont contournés.
4. La création produit un brouillon sans effet métier prématuré.
5. Le visa applique les effets et l’état validé ensemble ; une erreur en cours de visa annule tous les changements.
6. Les préconditions sont revérifiées au visa après une modification concurrente des données.
7. Modification/suppression d’un brouillon fonctionnent ; un acte visé reste protégé.
8. Les historiques personne/demande, fiche acte, carte et recettes reflètent correctement l’opération.
9. Tester le chemin via l’écran et les actions APJ génériques ; vérifier les données Oracle après succès et après rollback.
10. Ajouter le cas au jeu de démonstration si utile et consigner le résultat dans [recette.md](recette.md).

## 6. Checklist de fichiers

| Besoin | Fichiers généralement concernés |
|---|---|
| Nouveau code de type, opération existante, tarif/champs | `data/5-seed.sql` (ou CRUD web en base locale) |
| Nouvelle opération | `OperationActe.cs`, `OperationActeChamp.cs`, `Acte.cs`, `data/4-schema.sql` (contrainte `CHECK`) et `data/5-seed.sql` |
| Interaction ou validation dynamique | `src/Commune.War/Pages/Actes/Saisie.cshtml`, éventuellement `Program.cs` |
| Nouveau champ d’acte | `data/4-schema.sql`, propriété/mapping `Acte.cs`, formulaires, lectures SQL, vues et modèles `…Lib` ; éventuellement la liste autorisée de `TypeActeChamp.cs` |
| Nouvel effet sur une table existante | `Acte.cs` et modèle métier concerné (`Personne.cs`, `Residence.cs`, `Mariage.cs`, etc.) |
| Nouvelle table ou vue | `data/4-schema.sql`, `data/drop.sql` si besoin, modèle métier/lecture, scripts seed et pages pertinentes |
| Action HTTP spéciale | `apresTarif.cshtml` ou `apresMultiple.cshtml` seulement si le flux normal ne convient pas ; garder la logique métier dans les modèles |

## 7. Pièges fréquents

- Un **nouveau code de type** n’est pas un nouvel enum : privilégier une opération existante si son comportement correspond réellement.
- Ajouter une valeur dans `OperationActe` sans ligne `TYPE_ACTE` correspondante bloque le démarrage.
- Ajouter uniquement le `CASE` dans `AppliquerEffets()` oublie les préconditions, la cardinalité, l’UI et les cas personne décédée.
- Un contrôle JavaScript améliore l’expérience mais n’est jamais une protection métier ; refaire le contrôle côté serveur et au visa.
- Les opérations possibles en base sont contraintes par le `CHECK` `typeacte_operation_ck` dans `4-schema.sql`.
- Les nouveaux champs dynamiques doivent être ajoutés à `TypeActeChamp.ChampsAutorises` et au rendu/traitement associé ; l’ajout d’une ligne SQL seule ne crée pas un contrôle HTML.
- Ne pas insérer des valeurs utilisateur dans du SQL par concaténation. Utiliser `Db` et ses paramètres ; une concaténation dynamique ne peut porter que sur des éléments constants/whitelistés.
- Un test unitaire ou compilation ne prouve pas l’atomicité Oracle ; tester un échec après le premier INSERT et vérifier le rollback des deux objets.
