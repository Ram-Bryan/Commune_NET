# Architecture technique de l'APJ

> **Objet de ce document**
> Décrire de façon détaillée le fonctionnement du framework **APJ** (originellement Java/JSP/EJB) tel qu'il est utilisé par l'application cinéma **Akoho**, puis son portage **C#/Razor**. On y explique : les classes, les héritages, la couche base de données, la couche affichage, la couche « métier » (EJB), le rôle exact du contrôleur `apresTarif.jsp`, et **chaque point de passage des données** (requête HTTP → objet Java/C# → SQL → base → retour HTML).
>
> Le document couvre les deux implémentations :
> - **Java** de référence : `docs/framework/apj-core/`, `arbiochem-ejb/src/java/`, `arbiochem-war/web/pages/`
> - **C#** portée : `docs/framework/csharp/NET/src/ApjCore/`, `dotnet/ejb/`, `dotnet/war/`
>
> Tous les chemins cités sont relatifs à la racine du dépôt.

---

## Table des matières

1. [Vue d'ensemble en trois couches](#1-vue-densemble-en-trois-couches)
2. [Arborescence et rôles des répertoires](#2-arborescence-et-rôles-des-répertoires)
3. [Le point d'entrée web : `module.jsp` / `Module.cshtml`](#3-le-point-dentrée-web--modulejsp--modulecshtml)
4. [La couche `bean` : le mapping objet ↔ table](#4-la-couche-bean--le-mapping-objet--table)
5. [La réflexion au cœur du framework : `ListeColonneTable`](#5-la-réflexion-au-cœur-du-framework--listecolonnétable)
6. [Les requêtes : `CGenUtil`](#6-les-requêtes--cgenutil)
7. [La connexion : `UtilDB`](#7-la-connexion--utildb)
8. [La couche `affichage` : pages, formulaires, champs](#8-la-couche-affichage--pages-formulaires-champs)
9. [La couche `user` (EJB) : `UserEJB` / `UserEJBBean`](#9-la-couche-user-ejb--userejb--userejbbean)
10. [Les utilitaires d'écriture : `CreateObject`, `UpdateObject`, `ValiderObject`](#10-les-utilitaires-décriture--createobject-updateobject-validerobject)
11. [Le contrôleur `apresTarif.jsp` en détail](#11-le-contrôleur-aprestarifjsp-en-détail)
12. [Le contrôleur `apresMultiple.jsp`](#12-le-contrôleur-apresmultiplejsp)
13. [Cycle de vie complet d'une insertion (bout en bout)](#13-cycle-de-vie-complet-dune-insertion-bout-en-bout)
14. [SQL réellement généré](#14-sql-réellement-généré)
15. [Transactions et historique](#15-transactions-et-historique)
16. [Sécurité, rôles et utilisateur](#16-sécurité-rôles-et-utilisateur)
17. [Le portage C# (Razor)](#17-le-portage-c-razor)
18. [Tableau de correspondance Java ↔ C#](#18-tableau-de-correspondance-java--c)
19. [Correspondance des URLs et des paramètres](#19-correspondance-des-urls-et-des-paramètres)
20. [Différences assumées et limites du portage](#20-différences-assumées-et-limites-du-portage)
21. [Glossaire](#21-glossaire)

---

## 1. Vue d'ensemble en trois couches

L'APJ est un **framework de gestion de données piloté par le modèle objet**. Il n'y a pas de couche DAO écrite à la main : chaque table est représentée par une classe Java/C# dont les **attributs** portent le nom des **colonnes**, et les opérations CRUD sont générées par **réflexion**.

```
┌──────────────────────────────────────────────────────────────────────┐
│  NAVIGATEUR                                                          │
│  GET/POST  module.jsp?but=<page>.jsp   + paramètres du formulaire     │
└───────────────────────────────┬──────────────────────────────────────┘
                                │ HTTP
┌───────────────────────────────▼──────────────────────────────────────┐
│  COUCHE VUE / AFFICHAGE      (arbiochem-war/web/pages, ApjCore.Affichage) │
│  - module.jsp          : dispatcher + gabarit (header/menu/footer)   │
│  - *-saisie.jsp        : formulaire généré par PageInsert            │
│  - *-fiche.jsp         : consultation générée par PageConsulte       │
│  - *-liste.jsp         : recherche générée par PageRecherche         │
│  - apresTarif.jsp      : CONTRÔLEUR d'écriture (insert/update/...)   │
│  - apresMultiple.jsp   : CONTRÔLEUR multi-lignes                     │
└───────────────────────────────┬──────────────────────────────────────┘
                                │ appels Java
┌───────────────────────────────▼──────────────────────────────────────┐
│  COUCHE MÉTIER / EJB         (arbiochem-ejb/src/java/user)           │
│  UserEJB (interface) / UserEJBBean (implémentation)                  │
│  - createObject / updateObject / validerObject / deleteObject ...    │
│  - CreateObject / UpdateObject / ValiderObject (helpers)             │
│  - ActionRole (contrôle de droits)                                   │
│  - MapUtilisateur (utilisateur connecté)                             │
└───────────────────────────────┬──────────────────────────────────────┘
                                │ appels bean
┌───────────────────────────────▼──────────────────────────────────────┐
│  COUCHE BEAN / MAPPING       (docs/framework/apj-core/bean)          │
│  ClassMAPTable  (CRUD par réflexion, PK, SQL, historique)            │
│    ├── ClassUser     (ajoute iduser)                                 │
│    │     └── ClassEtat  (ajoute etat, visa, annulation)              │
│    │           ├── ClassMere  (relation mère → filles)               │
│    │           └── ClassFille (relation fille → mère)                │
│    └── TypeObjet     (id + val : tables de référence)                │
│  CGenUtil       (rechercher, makeWhere, hydratation ResultSet)       │
│  ListeColonneTable (réflexion champs ↔ colonnes)                     │
│  UtilDB         (connexion JDBC / ADO.NET)                           │
└───────────────────────────────┬──────────────────────────────────────┘
                                │ JDBC / ADO.NET
┌───────────────────────────────▼──────────────────────────────────────┐
│  BASE ORACLE  (schéma AKOHO)                                         │
│  Tables métier (CINEMA_*, CATEGORIE, ...) + tables techniques        │
│  HISTORIQUE, ACTIONROLE, UTILISATEUR, MENUDYNAMIQUE, USERMENU, ROLES │
│  Séquences (getSeq...)                                               │
└──────────────────────────────────────────────────────────────────────┘
```

**Idée centrale** : une page de saisie ne fait pas de SQL. Elle instancie un objet métier (`new CinemaCategorie()`), le remplit à partir de la requête HTTP (`PageInsert.getObjectAvecValeur()`), puis délègue l'écriture à l'EJB (`u.createObject(o)`). Celui-ci appelle `ClassMAPTable.createObject(...)` qui génère l'`INSERT` par introspection.

---

## 2. Arborescence et rôles des répertoires

### 2.1 Projet Java d'origine

```
arbiochem-war/web/pages/            → JSP = couche vue + contrôleurs
  module.jsp                        → dispatcher général (gabarit)
  security-login.jsp                → garde d'authentification (session "u")
  apresTarif.jsp                    → contrôleur d'écriture mono-objet
  apresMultiple.jsp                 → contrôleur d'écriture multi-lignes
  <module>/<ecran>-saisie.jsp       → formulaire d'insertion/modification
  <module>/<ecran>-fiche.jsp        → fiche de consultation
  <module>/<ecran>-liste.jsp        → liste + recherche paginée
  elements/                         → header, menu, footer, css, js
  apjplugins/                       → JS du framework (champcalcul, autocomplete…)

arbiochem-ejb/src/java/             → couche métier (EJB)
  user/UserEJB.java                 → interface du service utilisateur
  user/UserEJBBean.java             → implémentation (~4150 lignes)
  user/CreateObject.java            → helper d'insertion
  user/UpdateObject.java            → helper de modification
  user/ValiderObject.java           → helper de validation (visa)
  utilisateur/ActionRole.java       → règles de droits par action/table
  <module>/<Classe>.java            → entités métier (ex. annexe/Categorie.java)

docs/framework/apj-core/           → framework APJ "bean + affichage"
  bean/ClassMAPTable.java           → socle CRUD par réflexion (~3220 lignes)
  bean/ClassUser.java               → + iduser
  bean/ClassEtat.java               → + etat / visa / annulation
  bean/ClassMere.java               → relation mère/filles
  bean/ClassFille.java              → relation fille/mère
  bean/TypeObjet.java               → table de référence id+val
  bean/CGenUtil.java                → recherche + hydratation (~2470 lignes)
  bean/ListeColonneTable.java       → introspection champs ↔ colonnes
  bean/Champ.java                   → description d'une colonne
  bean/MapHistorique.java           → trace des opérations
  affichage/Page.java               → socle des pages
  affichage/PageInsert.java         → formulaire d'insertion
  affichage/PageConsulte.java       → fiche de consultation
  affichage/PageRecherche.java      → liste + recherche
  affichage/Formulaire.java         → génération HTML des formulaires
  affichage/Champ.java              → génération HTML d'un champ
  utilitaire/UtilDB.java            → connexion JDBC
  utilitaire/ConstanteEtat.java     → constantes d'états (1, 9, 11…)
  historique/MapUtilisateur.java    → utilisateur connecté
```

### 2.2 Projet C# porté

```
dotnet/ejb/Models/                  → entités cinéma (CinemaCategorie, CinemaFilm…)
dotnet/ejb/User/                    → équivalent de arbiochem-ejb/src/java/user
  UserEJB.cs                        → interface
  UserEJBBean.cs                    → implémentation
  CreateObject.cs / UpdateObject.cs / ValiderObject.cs
  ActionRole.cs
dotnet/war/Program.cs               → hôte ASP.NET Core (auth, Oracle, /autocomplete)
dotnet/war/Pages/Module.cshtml      → dispatcher /module.jsp
dotnet/war/Pages/_Layout.cshtml     → gabarit (sidebar bleue, menu, JS APJ)
dotnet/war/Pages/Cinema/*.cshtml    → pages converties (saisie, fiche, liste)
docs/framework/csharp/NET/src/ApjCore/ → framework porté (Bean, Affichage, History…)
```

> Le portage C# conserve **les mêmes noms de classes, méthodes et conventions** que Java (`getTuppleID`, `setNomTable`, `createObject`, etc.) afin que le code métier et les pages soient transposables presque ligne à ligne.

---

## 3. Le point d'entrée web : `module.jsp` / `Module.cshtml`

### 3.1 `module.jsp` (Java) — dispatcher et gabarit

Fichier : `arbiochem-war/web/pages/module.jsp`

```jsp
<%
    String but = "index.jsp";              // page à inclure
    String lien = "module.jsp";            // URL de base pour les redirections
    String menu = "elements/menu/";
    ...
    langue = (String) session.getAttribute("langue");
%>
<%@include file="security-login.jsp"%>     // exige session "u"
<%
    if ((request.getParameter("but") != null) && session.getAttribute("u") != null) {
        but = request.getParameter("but"); // page réellement incluse
    } else { /* alerte + retour index.jsp */ }
%>
...
<jsp:include page='elements/header.jsp'/>
<jsp:include page='elements/menu/module.jsp'/>
...
<div id="butjsp"> <jsp:include page="<%=but%>"/></div>
...
<jsp:include page='elements/footer.jsp'/>
```

Points clés :

1. **`but`** est le seul paramètre qui choisit la page. Exemple : `module.jsp?but=cinema/categorie-saisie.jsp`.
2. **`security-login.jsp`** vérifie `session.getAttribute("u")`. Si absent, redirection vers `index.jsp` en conservant la query string.
3. Le gabarit HTML (header, menu latéral, footer, inclusion des CSS/JS) est **toujours le même**. La page métier est injectée dans `<div id="butjsp">`.
4. `lien` vaut `"module.jsp"` : c'est la base utilisée par les contrôleurs pour construire leurs redirections.
5. Le menu latéral est construit par `elements/menu/module.jsp` à partir de la table `MENUDYNAMIQUE` et des droits (`USERMENU`, `ACTIONROLE`).
6. Les scripts du framework sont chargés globalement : `champcalcul.js`, `champdate.js`, `champautocomplete.js`, `addLine.js`, `moreAction.js`.

> Il n'y a **pas de contrôleur central type MVC**. Chaque JSP est à la fois vue et contrôleur ; `module.jsp` n'est qu'un « layout » qui inclut la bonne page.

### 3.2 `Module.cshtml` (C#) — équivalent du dispatcher

Fichier : `dotnet/war/Pages/Module.cshtml`

```csharp
@page "/module.jsp"
@{
    string target = Request.Query["but"].ToString();
    string pageName = "Index";

    if (!string.IsNullOrWhiteSpace(target))
    {
        string fileName = System.IO.Path.GetFileNameWithoutExtension(target);
        pageName = string.Concat(fileName.Split('-', StringSplitOptions.RemoveEmptyEntries)
            .Select(part => char.ToUpperInvariant(part[0]) + part.Substring(1)));
        // cas particuliers
        if (string.Equals(fileName, "reservation-det", ...)) pageName = "ReservationDetails";
        ...
    }

    string partialPath = pageName == "Index"
        ? "/Pages/Index.cshtml"
        : "/Pages/Cinema/" + pageName + ".cshtml";
}
@await Html.PartialAsync(partialPath)
```

Mapping : `but=cinema/categorie-saisie.jsp` → fichier `categorie-saisie` → `CategorieSaisie` → `Pages/Cinema/CategorieSaisie.cshtml`.

Le gabarit est fourni par `Pages/_Layout.cshtml` (équivalent de `module.jsp` + header/menu/footer), appliqué automatiquement via `_ViewStart.cshtml`. Les `AuthorizeFolder`/`AllowAnonymousToPage` de `Program.cs` remplacent `security-login.jsp`.

---

## 4. La couche `bean` : le mapping objet ↔ table

### 4.1 `ClassMAPTable` — le socle

Fichier : `docs/framework/apj-core/bean/ClassMAPTable.java`

C'est une **classe abstraite** dont héritent toutes les entités. Elle ne connaît pas les colonnes à l'avance : elle les découvre par **réflexion** sur les attributs de la sous-classe et sur les métadonnées JDBC de la table.

Attributs internes principaux :

```java
String nomTable;              // table réelle (ex. "CINEMA_CATEGORIE")
String nomTableSelect;        // vue/table de lecture (par défaut = nomTable)
String nomProcedureSequence;  // séquence Oracle pour la PK
String INDICE_PK;             // préfixe de la PK (ex. "CCAT")
int longuerClePrimaire;       // nb de chiffres de la partie numérique
String columnlibelle;         // colonne servant de libellé
String mode;                  // "modif" | "select" | "annul" | "groupe"
...
```

Méthodes abstraites que **chaque entité doit implémenter** :

```java
public abstract String getTuppleID();       // valeur de la clé primaire
public abstract String getAttributIDName(); // nom de l'attribut clé (ex. "id")
```

Méthodes concrètes essentielles :

| Méthode | Rôle |
|---|---|
| `getNomTable()` / `setNomTable()` | table cible (fallback : `nomTableSelect`, sinon nom de classe ; `setNomTable` ignore `null`/vide) |
| `getNomTableSelect()` | table/vue de lecture (permet une vue différente de la table d'écriture) |
| `getClassName()` | `getClass().getName()` — sert à la ré-instanciation par réflexion |
| `makePK(Connection)` | fabrique la clé : `INDICE_PK` + numéro de séquence complété |
| `construirePK(Connection)` | affecte `makePK()` à l'attribut clé |
| `controler(Connection)` | hook de validation **avant** insertion (surchargé par les entités) |
| `controlerUpdate(Connection)` | hook de validation avant modification |
| `getValChamp(String)` / `setValChamp(...)` | accès générique à un attribut par son nom |
| `getFieldList()` | liste des `Field` (attributs) via `ListeColonneTable` |
| `createObject(String u, Connection c)` | **insertion** complète |
| `updateObject(String u, Connection c)` | **modification** complète |
| `deleteToTableWithHisto(...)` | **suppression** + historique |
| `getById(id, table, c)` | lecture d'un enregistrement par PK |
| `insertToTable(c)` / `updateToTable(c)` / `deleteToTable(c)` | SQL bas niveau |

#### `createObject` : le chemin d'insertion

```java
public ClassMAPTable createObject(String u, Connection c) throws Exception {
    this.controler(c);                                   // 1. contrôles métier
    if (this.getMessageNotif() != null && !this.getMessageNotif().isEmpty())
        this.creerNotification(u, c);                    // 2. notifications éventuelles
    if (this.getTuppleID() == null
        || this.getTuppleID().compareToIgnoreCase("") == 0
        || this.getTuppleID().compareToIgnoreCase("0") == 0)
        this.construirePK(c);                            // 3. PK si absente
    this.insertToTableWithHisto(u, c);                   // 4. INSERT + historique
    this.fichierUploadInsert(u, c);                      // 5. pièces jointes éventuelles
    return this;
}
```

#### `makePK` : fabrique de clé primaire

```java
public String makePK(Connection c) throws Exception {
    int maxSeq = Utilitaire.getMaxSeq(this.nomProcedureSequence, c); // nextval séquence
    String nombre = Utilitaire.completerInt(this.longuerClePrimaire, maxSeq); // zéros à gauche
    if (this.isSynchro())
        return this.INDICE_PK + nombre + Utilitaire.heureCouranteHMSSansSeparateur();
    return this.INDICE_PK + nombre;
}
```

Exemple : préfixe `CCAT`, séquence = 123, longueur = 6 → **`CCAT000123`**. (La séquence Oracle est lue via `getMaxSeq` qui exécute `select <sequence>.nextval from dual`.)

#### `getById` : lecture par clé

```java
public ClassMAPTable getById(String id, String nTable, Connection c) throws Exception {
    if (nTable != null) this.setNomTable(nTable);
    if (c == null) { c = new UtilDB().GetConn(); estOuvert = true; }
    this.setTuppleId(id);                 // affecte la PK via setValChamp
    ClassMAPTable[] valiny = (ClassMAPTable[]) CGenUtil.rechercher(this, null, null, c, "");
    return valiny.length > 0 ? valiny[0] : null;
}
```

Autrement dit : **`getById` n'est qu'un `rechercher` avec la PK renseignée**. C'est `makeWhere` qui produit le `where id like '...'`.

### 4.2 `ClassUser` — ajoute l'utilisateur

Fichier : `docs/framework/apj-core/bean/ClassUser.java`

```java
public class ClassUser extends ClassMAPTable implements Serializable {
    private String iduser;
    public String getIduser() { return iduser; }
    public void setIduser(String iduser) { this.iduser = iduser; }
}
```

Toute table possédant une colonne `iduser` doit hériter de `ClassUser` (ou de `ClassEtat`, qui en hérite). Les helpers d'écriture y injectent automatiquement l'utilisateur courant.

### 4.3 `ClassEtat` — ajoute l'état et le cycle de vie

Fichier : `docs/framework/apj-core/bean/ClassEtat.java`

```java
public abstract class ClassEtat extends ClassUser {   // iduser vient de ClassUser
    int etat = 1;                       // état par défaut : créé
    String[] roleValidation = null;     // rôles autorisés à viser (ordre hiérarchique)
    private boolean isHierarchique = false;
    // NB : actionValidation, messageNotif, etc. sont définis dans ClassMAPTable
    ...
}
```

États standards (`utilitaire/ConstanteEtat.java`) :

| Constante | Valeur | Signification |
|---|---|---|
| `getEtatAnnuler()` | 0 | annulé |
| `getEtatCreer()` | 1 | créé / brouillon |
| `getEtatCloture()` | 9 | clôturé |
| `getEtatValider()` | 11 | visé / validé |
| `getPayer()` | 40 | payé |
| valeurs spécifiques | 6, 8, 12, 13, 15, 19, 21, 30, 31, 34… | états métier dédiés |

> Attention : `ClassEtat` initialise `etat = 1`. `CreateObject` réaffecte aussi `etat = 1` à l'insertion. `updateObject` de `ClassEtat` **refuse** la modification si `etat >= getEtatValider()` (11).

Méthodes clés :

```java
// Validation simple : passe l'état à "visé" puis met à jour avec historique.
public Object validerObject(String u, Connection c) throws Exception {
    this.setMode("modif");
    this.controlerUpdate(c);
    if (messageNotif non vide) this.creerNotification(u, c);
    boolean estHierarchique = this.getIsHierarchique() || this.getRoleValidation() != null;
    if (this.getEtat() > 0 && this.getEtat() < ConstanteEtat.getEtatValider() && !estHierarchique)
        this.setEtat(ConstanteEtat.getEtatValider());
    this.setActionValidation("Validation");
    this.updateToTableWithHisto(u, c);
    return this;
}

// Visa hiérarchique : vérifie le rôle de l'utilisateur dans ROLE_VALIDATION,
// l'ordre des validateurs, puis applique l'état cible.
public void viser(UserEJB user, Connection c) throws Exception { ... }
```

`viser` gère :
- la recherche des `RoleValidation` correspondant à la classe (`mapping`) ;
- le contrôle que l'utilisateur a bien le rôle attendu ;
- l'ordre de validation (rôle précédent déjà passé ?) via `MapHistorique` ;
- l'état cible (`rltab[indexe].getValeurEtat()`).

Les contrôles d'annulation :

```java
public void controleAnnuler(Connection c) { if (etat >= etatValider) throw ...; }
public void controleAnnulerVisa(Connection c) { if (etat > etatValider) throw ...; }
```

### 4.4 `ClassMere` et `ClassFille` — relations maître/détail

Fichiers : `docs/framework/apj-core/bean/ClassMere.java`, `ClassFille.java`

- **`ClassMere extends ClassEtat`** : possède un tableau `ClassFille[] fille` et le nom de la colonne de liaison (`liaisonFille`).
- **`ClassFille extends ClassEtat`** : possède la référence vers la mère (`mere`) et la colonne qui la porte.

```java
// ClassMere : insère la mère puis chaque fille, en renseignant la FK.
public ClassMAPTable createObject(String u, Connection c) throws Exception {
    ClassMAPTable ret = super.createObject(u, c);
    if (fille != null) {
        for (ClassFille f : fille) {
            if (f.getValInsert(getLiaisonFille()) == null
                || !getTuppleID().equals(f.getValInsert(getLiaisonFille())))
                f.setValChamp(getLiaisonFille(), getTuppleID());
            f.createObject(u, c);
        }
    }
    return ret;
}
```

Méthodes utiles :

| Méthode | Rôle |
|---|---|
| `ajouterFille(ClassFille)` | ajoute une ligne détail au tableau |
| `getFille(nomTable, c, apresWhere)` | lit les filles depuis la base |
| `createObjectMultiple(u, c)` | insère la mère + toutes les filles |
| `createObjectFilleMultiple(u, c)` | insère uniquement les filles |
| `getLiaisonFille()` / `setLiaisonFille()` | nom de la colonne FK côté fille |

### 4.5 `TypeObjet` — tables de référence

Fichier : `docs/framework/apj-core/bean/TypeObjet.java`

Squelette standard pour les tables « id + val » (catégories, types, statuts…). Exemple Java réel : `annexe/Categorie.java` :

```java
public class Categorie extends TypeObjet {
    String idTypeProduit;

    public Categorie() { this.setNomTable("CATEGORIE"); }

    @Override
    public void construirePK(Connection c) throws Exception {
        this.preparePk("CTG", "getSeqCategorie");
        this.setId(makePK(c));
    }

    @Override public String[] getMotCles()    { return new String[]{"id","val"}; }
    @Override public String[] getValMotCles() { return new String[]{"val"}; }
}
```

### 4.6 Exemple concret d'entité cinéma (C#)

Fichier : `dotnet/ejb/Models/CinemaCategorie.cs`

```csharp
public sealed class CinemaCategorie : ClassMAPTable
{
    public CinemaCategorie() { setNomTable("cinema_categorie"); }

    public string id { get; set; }
    public string libelle { get; set; }

    public override string getTuppleID() => id;
    public override string getAttributIDName() => "id";

    public override void construirePK(DbConnection connection)
    {
        preparePk("CCAT", "getseq_cinema_categorie");
        id = makePK(connection);
    }

    public override string[] getMotCles() => new[] { "libelle" };
    public override string[] getValMotCles() => new[] { "libelle" };

    public string getId() => id;
    public void setId(string id) => this.id = id;
    public string getLibelle() => libelle;
    public void setLibelle(string libelle) => this.libelle = libelle;
}
```

> **Règle d'or** : un attribut public (ou une propriété) dont le nom est identique à une colonne de la table devient automatiquement une colonne lue/écrite. Les attributs qui ne correspondent à aucune colonne sont simplement ignorés lors du SQL.

---

## 5. La réflexion au cœur du framework : `ListeColonneTable`

Fichier : `docs/framework/apj-core/bean/ListeColonneTable.java`

Cette classe fait le pont entre **les attributs Java** et **les colonnes JDBC**. Elle met en cache trois choses :

```java
static Hashtable listeFieldHeritage;   // champs de la classe + de ses ancêtres
static Hashtable listeColPTable;       // colonnes de la table (métadonnées JDBC)
static Hashtable classeEtPackage;      // package de la classe
```

### 5.1 `getFieldListeHeritage(e)` — remonter la hiérarchie

```java
Field[] prim = e.getClass().getDeclaredFields();   // champs déclarés dans la classe
Class<?> p = e.getClass().getSuperclass();
while (!p.getName().endsWith("ClassMAPTable")) {   // tant qu'on n'est pas au socle
    listeF.addAll(Arrays.asList(p.getDeclaredFields()));
    p = p.getSuperclass();
}
```

On collecte donc les champs de la classe concrète **et de tous ses parents** (jusqu'à `ClassMAPTable` exclu). C'est ainsi qu'un `CinemaReservation extends ClassEtat` récupère `etat` et `iduser` en plus de ses propres champs.

### 5.2 `getChampFromTable(nomT, c)` — lire les métadonnées

Interroge le `ResultSetMetaData` (ou `DatabaseMetaData`) pour obtenir, pour chaque colonne : nom, type SQL (`VARCHAR2`, `NUMBER`, `DATE`…), précision, et le nom du champ Java correspondant (`nomClasse`).

### 5.3 `getChampBase(e, c)` — l'intersection

```java
Field[] fieldlist = getFieldListeHeritage(e);
Vector<Field> intersect = new Vector<>();
for (Champ colonne : colonnesDeLaTable)
    for (Field f : fieldlist)
        if (colonne.getNomColonne().equalsIgnoreCase(f.getName()))
            intersect.add(f);       // on ne garde QUE les attributs qui sont des colonnes
return intersect.toArray(new Field[0]);
```

C'est **cette liste** qui pilote :
- la liste des colonnes de l'`INSERT` / `UPDATE` ;
- les paramètres à binder ;
- les champs à hydrater après un `SELECT`.

### 5.4 `getFromListe(e, c)` — la liste enrichie

Renvoie des `Champ[]` (nom colonne, nom attribut, type SQL, type Java, précision, libellé…). C'est utilisé partout : `makeWhere`, `transformeDataReader`, `PageInsert.makeFormulaire`, etc.

---

## 6. Les requêtes : `CGenUtil`

Fichier : `docs/framework/apj-core/bean/CGenUtil.java` (~2470 lignes). C'est la « bibliothèque de requêtes » du framework : aucune requête n'est écrite à la main dans les pages.

### 6.1 `rechercher` — le SELECT générique

```java
public static Object[] rechercher(ClassMAPTable e, String[] colInt, String[] valInt,
                                  Connection c, String apresWhere) throws Exception {
    if (c == null) { c = new UtilDB().GetConn(); ifconnnull = true; }

    String comandeInterne = "select * from " + e.getNomTableSelect();
    comandeInterne += " where " + CGenUtil.makeWhere(e, c)
                    + CGenUtil.makeWhereIntervalle(colInt, valInt)
                    + " " + apresWhere;

    Statement cmd = c.createStatement();
    ResultSet dr = cmd.executeQuery(comandeInterne);
    return transformeDataReader(dr, e, c);   // hydratation par réflexion
}
```

Paramètres :
- `e` : objet « filtre » dont les attributs non vides deviennent des conditions ;
- `colInt` / `valInt` : colonnes d'intervalle (dates, numéros) ;
- `apresWhere` : clause supplémentaire libre (ex. `" and etat = 9 order by daty desc"`).

### 6.2 `makeWhere` — construire le WHERE depuis l'objet

```java
String retour = "1<2";
for (Champ ch : ListeColonneTable.getFromListe(e, con)) {
    Object valeurk = CGenUtil.getValeurFieldByMethod(e, ch.getNomClasse().getName());

    // on ignore les nombres, les dates, les null et les chaînes vides
    if (testNombre || testDaty || valeurk == null
        || valeurk.toString().isEmpty() || valeurk.toString().equals("%"))
        continue;

    if (e.isRecherchePrecis(champ)) {
        retour += makeConditionRechercheExacte(champ, valeurk);
    } else if (champ.equals(e.getAttributIDName())) {
        retour += " and " + champ + " like '" + valeur + "'";          // PK : égalité
    } else {
        retour += " and upper(" + champ + ") like upper('%" + valeur + "%')"; // texte : LIKE
    }
}
```

Donc un objet `CinemaCategorie` dont `libelle = "Action"` produit :

```sql
select * from cinema_categorie where 1<2 and upper(libelle) like upper('%Action%')
```

Et un `getById("CCAT000001")` produit :

```sql
select * from cinema_categorie where 1<2 and id like 'CCAT000001'
```

### 6.3 `transformeDataReader` — hydrater les objets

```java
Object[] transformeDataReader(ResultSet dr, ClassMAPTable e, Connection c) {
    Vector<ClassMAPTable> retour = new Vector<>();
    Champ[] listeChamp = ListeColonneTable.getFromListe(e, c);

    while (dr.next()) {
        // 1. ré-instancier la MÊME classe que le filtre
        ClassMAPTable ex = (ClassMAPTable) Class.forName(e.getClassName()).newInstance();
        ex.setMode("select");

        for (Champ ch : listeChamp) {
            // 2. si la colonne existe dans le ResultSet
            if (colonneAbsente(dr, ch)) continue;

            // 3. convertir selon le type SQL et affecter par réflexion
            if (ch.type == "NUMBER" && precision == 0) setValChamp(ex, champ, dr.getInt(...));
            if (ch.type == "NUMBER" && precision > 0) setValChamp(ex, champ, dr.getDouble(...));
            if (ch.type == "VARCHAR2" || ch.type == "CHAR") setValChamp(ex, champ, dr.getString(...));
            if (ch.type == "DATE") setValChamp(ex, champ, dr.getDate(...));
        }
        ex.setNomTable(e.getNomTableSelect());
        retour.add(ex);
    }
    // 4. retourner un tableau du type concret (CinemaCategorie[])
    return (Object[]) Array.newInstance(e.getClass(), retour.size());
}
```

C'est **le point de passage clé en lecture** : `ResultSet` → objet typé. La page récupère ensuite un `CinemaCategorie[]` et peut appeler `getLibelle()`.

### 6.4 Autres méthodes fréquentes

| Méthode | Rôle |
|---|---|
| `makePK(e, c)` / `save(e)` / `saveWithPKSeq(e)` | helpers de sauvegarde |
| `getMereAvecFille(mere, c, apresWhere)` | charge une mère **et** ses filles |
| `calculSommeNombre(...)` | agrégats (somme + count) pour tableaux de bord |
| `insertBatch(...)` | insertions en lot |
| `getListeChampPage(e, c)` | liste de colonnes pour une page paginée |

---

## 7. La connexion : `UtilDB`

Fichier : `docs/framework/apj-core/utilitaire/UtilDB.java`

### 7.1 Java

Deux modes :

```java
public Connection GetConn() {
    if (datasource == null) {
        // mode DriverManager direct (développement / hors serveur d'application)
        Class.forName(driver); // oracle.jdbc.driver.OracleDriver
        conn = DriverManager.getConnection(url, user, password);
        setDefaulteDateFormat(conn); // ALTER SESSION SET NLS_DATE_FORMAT='dd/mm/yyyy'
    } else {
        // mode JNDI (serveur d'application : JBoss/WildFly)
        DataSource ds = (DataSource) new InitialContext().lookup("java:/" + datasource);
        conn = ds.getConnection();
    }
    return conn;
}
```

Un second constructeur `UtilDB(user, pass)` utilise `java:VVFinances` (connexion « finances »).

### 7.2 C#

Fichier : `docs/framework/csharp/NET/src/ApjCore/Utilities/UtilDB.cs`

Pas de JNDI en .NET : la connexion est fournie par une **factory statique** :

```csharp
public static Func<DbConnection> ConnectionFactory { get; set; }
public static Func<DbConnection> FinanceConnectionFactory { get; set; }
```

Elle est branchée dans `dotnet/war/Program.cs` :

```csharp
string oracleConnection = Environment.GetEnvironmentVariable("CINEMA_ORACLE_CONNECTION_STRING")
    ?? builder.Configuration.GetConnectionString("CinemaOracle")
    ?? string.Empty;
UtilDB.ConnectionFactory = () => new OracleConnection(oracleConnection);
```

Wrapper de transaction :

```csharp
public void commitOFF()  // désactive l'auto-commit (setAutoCommit(false))
public void valider()    // commit
public void annuler()    // rollback
```

Et la création de commandes :

```csharp
public static DbCommand CreateCommand(DbConnection connection)
```

`OraclePlaceholderCommand` y convertit les `?` en `:0`, `:1`… car **Oracle n'accepte pas les `?`** en SQL natif (contrairement à ADO.NET/SQL Server). C'est un point de portage important.

---

## 8. La couche `affichage` : pages, formulaires, champs

Cette couche **génère le HTML** et **lie la requête HTTP à l'objet**. Elle ne contient aucune requête SQL directe (elle utilise `ListeColonneTable` et `CGenUtil`).

### 8.1 Hiérarchie

```
Page
 ├── PageInsert      (formulaire de saisie / modification)
 ├── PageConsulte    (fiche de consultation)
 └── PageRecherche   (liste + critères + pagination)
Formulaire            (collection de Champ + génération HTML)
Champ                 (un champ HTML : input, select, date, calculé…)
```

### 8.2 `Page` — le socle

Fichier : `docs/framework/apj-core/affichage/Page.java`

Porte les éléments communs :

```java
ClassMAPTable base;   // objet métier manipulé
Formulaire formu;     // formulaire associé
HttpServletRequest req;
String lien;          // URL de soumission (ex. "module.jsp")
String apres;         // page de retour après l'action
String titre;
UserEJB utilisateur;
```

Constructeur type :

```java
public Page(ClassMAPTable p, HttpServletRequest r) {
    this.setBase(p);
    this.setReq(r);
}
```

Le **binding requête → objet** est fait par `getObjectAvecValeur()` :

```java
public ClassMAPTable getObjectAvecValeur() throws Exception {
    Field[] tempChamp = ListeColonneTable.getFieldListeHeritage(this.getBase());
    for (Field f : tempChamp) {
        String valeur = this.getParamSansNull(f.getName()); // request.getParameter(nom)
        if (f.getType() == String.class) setValChamp(base, f, valeur);
        if (f.getType() == java.sql.Date.class) setValChamp(base, f, Utilitaire.string_date("dd/MM/yyyy", valeur));
        if (f.getType() == double.class) setValChamp(base, f, new Double(Utilitaire.stringToDouble(valeur)));
        if (f.getType() == int.class) setValChamp(base, f, new Integer(Utilitaire.stringToInt(valeur)));
        ...
    }
    return this.getBase();
}
```

> **Point de passage n°1 (HTTP → objet)** : `request.getParameter("libelle")` → `base.libelle` via `setValChamp` (réflexion).

### 8.3 `PageInsert` — formulaire d'insertion / modification

Fichier : `docs/framework/apj-core/affichage/PageInsert.java`

Constructeur :

```java
public PageInsert(ClassMAPTable o, HttpServletRequest req, UserEJB u) throws Exception {
    this.setUtilisateur(u);
    this.setReq(req);

    if (req.getParameter("acte") != null && req.getParameter("acte").equalsIgnoreCase("update")) {
        // MODE MODIFICATION : on recharge l'objet depuis la base
        this.setCritere(o);
        this.makeCritere();
        this.getData();                 // SELECT via CGenUtil.rechercher
        this.makeFormulaireUpt();       // formulaire pré-rempli
        this.getFormu().getChamp("id").setAutre("readonly"); // PK non éditable
    } else if (req.getParameter("acte") != null && req.getParameter("acte").equalsIgnoreCase("dupliquer")) {
        // MODE DUPLICATION : on charge puis on vide la PK
        this.setCritere(o);
        this.makeCritere();
        this.getData();
        this.getBase().setTuppleId(null);
        this.makeFormulaireUpt();
        this.getFormu().getChamp(this.getBase().getAttributIDName()).setValeur(null);
    } else {
        // MODE CRÉATION : formulaire vide
        this.setBase(o);
        this.makeFormulaire();
    }
}
```

`makeFormulaire()` construit un `Champ` par colonne **sauf la PK** :

```java
Champ[] f = ListeColonneTable.getFromListe(this.getBase(), null);
for (Champ colonne : f) {
    if (colonne.getNomColonne().equalsIgnoreCase(getBase().getAttributIDName())) continue;
    Champ c;
    if (typeJava == double | int | float) c = new ChampCalcul(colonne); // champ calculé (JS)
    else if (typeJava == java.sql.Date)      c = new ChampDate(colonne); // sélecteur de date
    else { c = new Champ(colonne); c.setLibelle(colonne); c.setValeur(""); }
    c.setUserEJB(this.getUtilisateur());
    c.setAttribut(colonne.getNomColonne());
    ...
}
this.formu.setListeChamp(t);
this.formu.setObjet(this.getBase());
```

Côté JSP, le formulaire est émis par :

```jsp
<%= pi.getFormu().getHtmlInsert() %>
```

(ou `getHtmlNew()` / `getHtmlEnsemble()` selon le type de formulaire). Le HTML produit contient les `<input>` dont les `name` sont **exactement les noms de colonnes**.

### 8.4 `PageConsulte` — fiche de consultation

Fichier : `docs/framework/apj-core/affichage/PageConsulte.java`

```java
public void getData() throws Exception {
    // recharge l'objet par PK (request.getParameter("id")) via CGenUtil
}

public void makeHtml() {
    // génère un tableau libellé / valeur + boutons d'action
}
```

Elle produit la vue « lecture seule » : chaque colonne devient une ligne `<th>Libellé</th><td>valeur</td>`.

### 8.5 `PageRecherche` — liste + critères + pagination

Fichier : `docs/framework/apj-core/affichage/PageRecherche.java`

Constructeur typique :

```java
new PageRecherche(o, request, vrt, listInterval, nbRange, tabAff, nbAff)
```

- `o` : objet filtre (les paramètres GET remplissent ses attributs) ;
- `vrt` : colonnes de critères (champs de recherche) ;
- `listInterval` : colonnes d'intervalle (dates, montants) ;
- `nbRange` : nombre de lignes par page ;
- `tabAff` : colonnes à afficher dans le tableau ;
- `nbAff` : nombre de colonnes affichées.

Flux :
1. `makeCritere()` : lit les paramètres et remplit l'objet filtre ;
2. `getData()` : `SELECT ... WHERE makeWhere(...) ORDER BY ...` avec pagination `rownum` ;
3. `makeHtml()` : génère le tableau HTML + les liens de tri + la pagination.

### 8.6 `Formulaire` et `Champ`

Fichiers : `docs/framework/apj-core/affichage/Formulaire.java`, `Champ.java`

- `Formulaire` = collection ordonnée de `Champ` + l'objet métier cible + les boutons.
- `Champ` porte : nom, libellé, valeur, type, options (readonly, obligatoire, autocomplete…), et **génère le HTML**.

Types de champs :

| Classe | Usage |
|---|---|
| `Champ` | texte / nombre / select standard |
| `ChampDate` | sélecteur de date (format `dd/MM/yyyy`) |
| `ChampCalcul` | champ calculé côté JS (`champcalcul.js`) |
| `ChampAutoComplete` | champ avec autocomplétion AJAX |

Le JS `apjplugins/champautocomplete.js` appelle un endpoint (`/autocomplete` en C#) qui renvoie du JSON, puis remplit le champ et éventuellement les champs liés (hidden).

> **Point de passage n°2 (objet → HTML)** : `Champ.getHtml()` sérialise `valeur` dans un `<input name="<colonne>">` ; c'est ce qui permet, au POST suivant, de retrouver les paramètres par leur nom de colonne.

---

## 9. La couche `user` (EJB) : `UserEJB` / `UserEJBBean`

### 9.1 `UserEJB` — l'interface

Fichier : `arbiochem-ejb/src/java/user/UserEJB.java`

C'est le contrat du service « utilisateur + persistance ». Signatures principales :

```java
public interface UserEJB extends Serializable {
    MapUtilisateur getUser();
    ActionRole[] getActionRole();
    void testLogin(String user, String pass, String interim, String service);

    Object createObject(ClassMAPTable o);
    Object createObject(ClassMAPTable o, Connection c);
    Object updateObject(ClassMAPTable o);
    Object updateObject(ClassMAPTable o, Connection c);
    Object updateObjectSimple(ClassMAPTable o);
    Object validerObject(ClassMAPTable o);
    Object validerObject(ClassMAPTable o, Connection c);
    void deleteObject(ClassMAPTable o);
    void deleteObject(ClassMAPTable o, Connection c);
    Object[] getData(ClassMAPTable e, String req, Connection c);
    Object annulerObject(ClassMAPTable o);
    Object dupliquerObject(ClassMAPTable o, String mapFille, String nomColonneMere);
    ...
}
```

### 9.2 `UserEJBBean` — l'implémentation

Fichier : `arbiochem-ejb/src/java/user/UserEJBBean.java` (~4150 lignes)

Contient :
- l'utilisateur courant `u` (`MapUtilisateur`), la vue `uVue`, les rôles `actionRole` ;
- toute la logique CRUD et ses variantes (simple, multiple, batch, avec/sans connexion) ;
- les contrôles de droits (`ActionRole.estAutorise`) ;
- les recherches paginées (`getDataPage`, `getDataPageMax`, `getDataPageGroupe`) ;
- la gestion des états (valider, annuler, clôturer, payer…).

#### `createObject` : transaction complète

```java
public Object createObject(ClassMAPTable o) throws Exception {
    Connection c = null;
    try {
        c = new UtilDB().GetConn();
        c.setAutoCommit(false);          // transaction manuelle
        Object ob = createObject(o, c);
        c.commit();
        return ob;
    } catch (Exception ex) {
        c.rollback();
        throw ex;
    } finally {
        if (c != null) c.close();
    }
}
```

#### `createObject(o, c)` : contrôles + délégation

```java
public Object createObject(ClassMAPTable o, Connection c) throws Exception {
    // 1. contrôle de droits
    boolean estAutorise = ActionRole.estAutorise(this.getActionRole(), this.getuVue(), "insert", o);
    if (!estAutorise) throw new Exception("Action de creation non autorise ...");

    // 2. rang minimum
    if (u.getRang() < 1) throw new Exception("ERREUR DE DROIT");

    // 3. injection de l'utilisateur et du mode
    o.setUserEJBBean(this);
    if ("annul".equalsIgnoreCase(o.getMode())) {
        o.setMode("annul");
        CreateObject.createObject(o, c, u, this, listeConfig, getListeSource());
        return ValiderObject.validerObject(c, o, this, uVue, listeConfig);
    } else {
        o.setMode("modif");
        return CreateObject.createObject(o, c, u, this, listeConfig, getListeSource());
    }
}
```

#### `updateObject` / `validerObject` / `deleteObject`

```java
public Object updateObject(ClassMAPTable o, Connection c) throws Exception {
    // contrôle droits + UpdateObject.updateObject (injecte iduser puis updateToTableWithHisto)
}

public Object validerObject(ClassMAPTable o, Connection c) throws Exception {
    // contrôle droits + ValiderObject.validerObject (recharge, contrôle état, vise)
}

public void deleteObject(ClassMAPTable o, Connection c) throws Exception {
    // contrôle droits + deleteToTableWithHisto
}
```

### 9.3 `MapUtilisateur` — l'utilisateur connecté

Fichier : `docs/framework/apj-core/historique/MapUtilisateur.java`

```java
public class MapUtilisateur extends ClassMAPTable implements Serializable {
    private String loginuser;
    private String pwduser;
    private String idrole;
    private String nomuser;
    private String adruser;
    private String teluser;
    private int refuser;
    private int rang;
    MapRoles role;

    public MapUtilisateur() { this.setNomTable("utilisateur"); }
    ...
}
```

Table `UTILISATEUR` :

| Colonne | Rôle |
|---|---|
| `REFUSER` | PK numérique (identifiant utilisateur) |
| `LOGINUSER` | login |
| `PWDUSER` | mot de passe |
| `NOMUSER` | nom affiché |
| `ADRUSER` | direction / service (sert aux règles `ActionRole.direction`) |
| `TELUSER` | téléphone |
| `IDROLE` | rôle (jointure `ROLES`) |

Points de passage :
- L'utilisateur est stocké en **session** (`session.getAttribute("u")`) en Java.
- Il est stocké dans un **cookie d'authentification** en C# (`CookieAuthenticationDefaults`), puis reconstruit par `UserEJBBean.fromClaims(...)`.
- `getTuppleID()` renvoie `REFUSER` ; c'est cette valeur qui est écrite dans `iduser` et `IDUTILISATEUR` (historique).

### 9.4 `ActionRole` — les droits

Fichier : `docs/framework/apj-core2/utilisateur/ActionRole.java` (et port C# `dotnet/ejb/User/ActionRole.cs`)

Table `ACTIONROLE` :

| Colonne | Rôle |
|---|---|
| `ID` | PK (`ACT…`) |
| `NOMTABLEOBJET` | table concernée (ou vide = toutes) |
| `ACTION` | action autorisée (`insert`, `update`, `valider`, `delete`…) |
| `ROLEMINIMUM` | rang minimal de l'utilisateur |
| `DIRECTION` | direction(s) autorisée(s), `%` = toutes |
| `UTILISATEUR` | utilisateur(s) nommément autorisé(s) |
| `GROUPETABLE` | groupe de tables (ex. tables « cinéma ») |

```java
public static boolean estAutorise(ActionRole[] listeRole, MapUtilisateur user,
                                  String action, ClassMAPTable objet) throws Exception {
    if (objet.getNomTable().equalsIgnoreCase("HISTORIQUE") || user.getRang() >= rangDG)
        return true;
    if (listeRole == null || listeRole.length == 0)
        return true; // pas de règle = pas de restriction
    for (ActionRole rol : listeRole)
        if (rol.estAutorise(user, action, objet)) return true;
    return false;
}
```

`estAutorise(user, action, objet)` vérifie : direction, groupe de table, nom de table, rang minimum, action.

> En C#, `ActionRole.estAutorise(string action, ClassMAPTable objet)` renvoie **toujours `true`** (parité avec la surcharge Java utilisée dans `ValiderObject`). Le contrôle effectif se fait par les rôles chargés (`loadActionRoles`).

---

## 10. Les utilitaires d'écriture : `CreateObject`, `UpdateObject`, `ValiderObject`

Ces trois classes concrétisent la « politique d'écriture » indépendamment du type métier. Ce sont de **petites classes statiques** appelées par `UserEJBBean`.

### 10.1 `CreateObject.createObject`

Fichier : `arbiochem-ejb/src/java/user/CreateObject.java`

```java
public static Object createObject(ClassMAPTable o, Connection c, MapUtilisateur u,
                                  UserEJBBean user, Configuration[] listeConfig,
                                  TypeObjet[] listeSource) throws Exception {
    String refusers = u.getTuppleID();
    if (refusers != null && refusers.contains("/"))
        refusers = Utilitaire.split(refusers, "/")[0];

    if (o instanceof ClassEtat) {          // toute entité « état »
        o.setValChamp("etat", 1);           // état = créé
        o.setValChamp("iduser", refusers);  // traçabilité
    }
    if (o instanceof ClassUser) {           // toute entité « utilisateur »
        o.setValChamp("iduser", refusers);
    }
    return o.createObject(u.getTuppleID(), c); // → ClassMAPTable.createObject
}
```

Chaîne complète :

```
UserEJBBean.createObject
   └─ CreateObject.createObject
        └─ ClassMAPTable.createObject
             ├─ controler(c)
             ├─ creerNotification(c) si message
             ├─ construirePK(c) si id vide
             ├─ insertToTableWithHisto(u, c)
             │    ├─ MapHistorique(...).insertToTable(c)
             │    └─ this.insertToTable(c)   → INSERT réel
             └─ fichierUploadInsert(u, c)
```

Une seconde surcharge, utilisée par l'acte `insertWithAction`, fait explicitement `controler` → `construirePK` → `insertToTableWithHisto` → `commit`.

### 10.2 `UpdateObject.updateObject`

```java
public static Object updateObject(ClassMAPTable o, Connection c, MapUtilisateur u,
                                  UserEJBBean user) throws Exception {
    if (o instanceof ClassEtat || o instanceof ClassUser)
        o.setValChamp("iduser", u.getTuppleID());
    o.updateObject(u.getTuppleID(), c);   // → updateToTableWithHisto
    return o;
}
```

### 10.3 `ValiderObject.validerObject`

```java
public static Object validerObject(Connection c, ClassMAPTable o, UserEJBBean user,
                                   MapUtilisateur u, Configuration[] listeConfig) throws Exception {
    o.setMode("modif");
    ClassEtat[] lo;

    if (ActionRole.estAutorise("valider", o)) {
        if (o instanceof ClassEtat) {
            ClassEtat filtre = (ClassEtat) o.getClass().newInstance();
            filtre.setNomTable(o.getNomTable());

            if (o instanceof ClassMere) {
                // recharge la mère ET ses filles
                ClassMere mer = CGenUtil.getMereAvecFille((ClassMere) filtre, c, null);
                if (mer != null) lo = new ClassEtat[]{mer};
            } else {
                lo = (ClassEtat[]) CGenUtil.rechercher(filtre, null, null, c,
                        " and " + o.getAttributIDName() + "='" + o.getTuppleID() + "'");
            }

            if (lo.length == 0) throw new Exception("objet non existante dans " + filtre.getNomTable());
            if (lo[0].getEtat() >= ConstanteEtat.getEtatValider())
                throw new Exception("objet deja vise");

            o = lo[0];
            ((ClassEtat) o).viser(user, c);   // applique l'état cible + historique
        } else {
            o.setMode("modif");
            o.controler(c);
            user.updateEtat(o, ConstanteEtat.getEtatValider(), o.getValInsert(o.getAttributIDName()), c);
        }
        return o;
    }
    throw new Exception("Vous n'êtes pas autorisé à valider");
}
```

> Remarque : `ValiderObject` **recharge toujours l'objet** depuis la base (`filtre` + `rechercher`) au lieu de faire confiance à l'objet reçu du formulaire. C'est une protection contre les modifications d'état non contrôlées.

---

## 11. Le contrôleur `apresTarif.jsp` en détail

Fichier : `arbiochem-war/web/pages/apresTarif.jsp` (413 lignes)

C'est **le** point d'entrée d'écriture de l'application. Tous les formulaires de saisie y POSTent, avec deux paramètres structurants :

- `classe` : nom complet de la classe Java à instancier (ex. `annexe.Categorie`) ;
- `acte` : opération à effectuer (`insert`, `update`, `delete`, `valider`, `annuler`…) ;
- `bute` : page de retour après l'action ;
- `nomtable` : (optionnel) force la table cible ;
- `id` : PK pour les opérations qui en ont besoin ;
- `type` : type de bouton (défaut `"3"`).

### 11.1 En-tête : récupération des paramètres

```java
nomtable   = request.getParameter("nomtable");
typeBoutton = request.getParameter("type");
lien       = (String) session.getValue("lien");     // "module.jsp"
u          = (UserEJB) session.getAttribute("u");   // utilisateur connecté
acte       = request.getParameter("acte");
bute       = request.getParameter("bute");
action     = request.getParameter("action");
classe     = request.getParameter("classe");
id         = request.getParameter("id");
champReturn= request.getParameter("champReturn");

// Instanciation par réflexion : "annexe.Categorie" → new Categorie()
ClassMAPTable classTemp = (ClassMAPTable) Class.forName(classe).newInstance();

// Règle importante : un "insert" avec un id déjà fourni devient un "update"
if (acte.equalsIgnoreCase("insert")
    && request.getParameter(classTemp.getAttributIDName()) != null
    && !request.getParameter(classTemp.getAttributIDName()).isEmpty())
    acte = "update";

// Valeur par défaut du type de bouton
if (typeBoutton == null || typeBoutton.isEmpty()) typeBoutton = "3";
```

> **Point de passage n°3 (paramètres → dispatch)** : `Class.forName(classe)` instancie la bonne entité, puis `acte` sélectionne le bloc de traitement.

### 11.2 Tableau récapitulatif des actes (mono-objet)

| `acte` | Ce qui est fait | Détail |
|---|---|---|
| `insert` | création | `PageInsert` → `getObjectAvecValeur()` → `u.createObject(f)` |
| `insertWithAction` | création avec action | idem + `u.createObject(f, action)` |
| `update` | modification | `Page` → `getObjectAvecValeur()` → `u.updateObject(f)` |
| `updateMvt` | modification + visa | `updateObject` puis `validerObject` |
| `updatevalider` | modification + visa | idem (variante) |
| `dupliquer` | duplication | `u.dupliquerObject(t, classeFille, nomColonneMere)` |
| `savevalider` | créer puis viser | `createObject` puis `validerObject` |
| `valider` | visa | `u.validerObject(t)` sur un objet ne portant que l'id |
| `validerMvt` | visa caisse | `MvtCaisse.validerSimple(...)` |
| `delete` | suppression | `u.deleteObject(t)` |
| `deleteFille` | suppression fille | `u.deleteObjetFille(t)` |
| `annuler` | annulation | `u.annulerObject(t)` |
| `annulerVisa` | annuler le visa | `u.annulerVisa(t)` |
| `finaliser` | finalisation | `u.finaliser(t)` |
| `cloturer` | clôture | `u.cloturerObject(t)` |
| `payer` | paiement | `u.payerObject(t)` |
| `custom` | changement d'état nommé | `u.changeState(t, acteDetail)` |
| `insertUser` | créer un utilisateur | `u.createUtilisateurs(...)` |
| `insertMenu` | ajouter un menu à un utilisateur | `u.ajouterMenuUtilisateur(...)` |
| `insertMereLierFille` | lier mère + filles existantes | `u.insertMereLierFilles(...)` |
| `insertPlanning` | génération planning | `plan.genererPlanningSemaine(...)` |
| `disponible` | disponibilité ingrédient | `ing.produitDisponible(...)` |

### 11.3 Zoom sur les actes les plus utilisés

#### `insert` — création

```java
if (acte.compareToIgnoreCase("insert") == 0) {
    t = (ClassMAPTable) Class.forName(classe).newInstance();   // objet vide
    PageInsert p = new PageInsert(t, request);                  // binding
    ClassMAPTable f = p.getObjectAvecValeur();                  // HTTP → objet
    f.setNomTable(nomtable);                                    // table éventuelle
    ClassMAPTable o = (ClassMAPTable) u.createObject(f);        // INSERT + commit
    temp = o;
    if (o != null) id = o.getTuppleID();                        // récupère la PK générée
}
```

#### `update` — modification

```java
if (acte.compareToIgnoreCase("update") == 0) {
    t = (ClassMAPTable) Class.forName(classe).newInstance();
    Page p = new Page(t, request);
    ClassMAPTable f = p.getObjectAvecValeur();   // objet complet, id compris
    if (nomtable != null) f.setNomTable(nomtable);
    u.updateObject(f);                           // UPDATE + commit
    id = f.getTuppleID();
}
```

#### `delete` — suppression

```java
if (acte.compareToIgnoreCase("delete") == 0) {
    t = (ClassMAPTable) Class.forName(classe).newInstance();
    t.setValChamp(t.getAttributIDName(), request.getParameter("id")); // ne porte que l'id
    if (nomtable != null && !nomtable.isEmpty()) t.setNomTable(nomtable);
    u.deleteObject(t);                           // DELETE + historique + commit
}
```

#### `valider` — visa

```java
if (acte.compareToIgnoreCase("valider") == 0) {
    t = (ClassMAPTable) Class.forName(classe).newInstance();
    t.setValChamp(t.getAttributIDName(), request.getParameter("id"));
    if (nomtable != null && !nomtable.isEmpty()) t.setNomTable(nomtable);
    ClassMAPTable o = (ClassMAPTable) u.validerObject(t);  // recharge + vise
    temp = t;
    val = o.getTuppleID();
}
```

#### `dupliquer` — duplication

```java
if (acte.compareToIgnoreCase("dupliquer") == 0) {
    String classeFille    = request.getParameter("nomClasseFille");
    String nomColonneMere = request.getParameter("nomColonneMere");
    t = (ClassMAPTable) Class.forName(classe).newInstance();
    t.setValChamp(t.getAttributIDName(), request.getParameter("id"));
    if (nomtable != null && !nomtable.isEmpty()) t.setNomTable(nomtable);
    val = (String) u.dupliquerObject(t, classeFille, nomColonneMere);  // renvoie la nouvelle PK
    bute += "&nomtable=" + t.getNomTable();
}
```

### 11.4 Gestion des erreurs et redirection finale

À la fin, **toujours en JavaScript**, on redirige vers la page de retour en conservant l'id et des paramètres additionnels :

```jsp
<%
    String idAttributeName = "id";
    if (t != null && t.getAttributIDName() != null && !t.getAttributIDName().isEmpty())
        idAttributeName = t.getAttributIDName();
%>
<script language="JavaScript">
    document.location.replace("<%=lien%>?but=<%=bute + rajoutLie%>&valeur=<%=val%>&<%=idAttributeName%>=<%=Utilitaire.champNull(id)%>");
</script>
```

Les erreurs :

```jsp
<% } catch (ValidationException validation) { %>
    <script>
        var result = confirm("<%= validation.getMessageavalider() %>");
        if (result) document.location.replace("<%=lien%>?but=apresTarif.jsp&id=...&bute=<%=bute%>&acte=validerFF&classe=facture.FactureFournisseur");
        else history.back();
    </script>
<% } catch (Exception e) { %>
    <script> alert("<%=new String(e.getMessage().getBytes(), "UTF-8")%>"); history.back(); </script>
<% } %>
```

> **Point de passage n°4 (objet → redirect)** : la PK générée (`o.getTuppleID()`) est réinjectée dans l'URL de retour, ce qui permet à la fiche suivante d'afficher l'enregistrement qui vient d'être créé.

### 11.5 Paramètres additionnels (`rajoutLien`, `rajoutLienFormu`)

- `rajoutLien` : liste de noms de paramètres séparés par `-` ; leurs valeurs sont ré-appliquées à l'URL de retour (`&nom=valeur`). Utile pour conserver un contexte (ex. id du parent).
- `rajoutLienFormu` : même principe pour un unique couple `nom-valeur`.
- `champReturn` / `champUrl` : utilisés pour les popups ; forcent `bute = "popup/apresPopup.jsp"`.

---

## 12. Le contrôleur `apresMultiple.jsp`

Fichier : `arbiochem-war/web/pages/apresMultiple.jsp` (450 lignes)

Même logique que `apresTarif.jsp`, mais pour **plusieurs lignes à la fois** (tableaux éditables). Le paramètre `ben`/`nomtable` identifie la table, et les paramètres sont reçus sous forme de **tableaux** (`request.getParameterValues(...)`).

Actes spécifiques :

| `acte` | Rôle |
|---|---|
| `insert` | insertion multiple (mère + filles) |
| `insertSansControle` | insertion multiple sans contrôles |
| `updateInsert` | mise à jour ou insertion selon présence de l'id |
| `updateMultiple` | mise à jour d'un lot |
| `insertFille` / `insertFilleSeul` | insertion des filles |
| `deleteMultiple` | suppression d'un lot |
| `validerMultiple` | visa d'un lot |
| `validerTous` | visa de toutes les lignes |
| `updateSansControle` | mise à jour sans contrôles |
| `insertMereLierFille` | liaison mère/filles |
| `viserTraite` / `viserTraiteSimple` | visa spécifique |

Exemple `insert` :

```java
if (acte.compareToIgnoreCase("insert") == 0) {
    t = (ClassMAPTable) Class.forName(classe).newInstance();
    PageInsertMultiple p = new PageInsertMultiple(t, request);
    ClassMAPTable[] f = p.getObjectAvecValeurMultiple();  // un objet par ligne
    f[0].setNomTable(nomtable);
    ClassMAPTable o = (ClassMAPTable) u.createObjectMultiple(f, ...);
}
```

La différence fondamentale : `getObjectAvecValeurMultiple()` lit `request.getParameterValues("colonne")` et fabrique **un tableau d'objets**, un par indice de ligne. L'EJB insère ensuite chaque objet dans la même transaction.

---

## 13. Cycle de vie complet d'une insertion (bout en bout)

Exemple : création d'une catégorie cinéma via `categorie-saisie.jsp` (Java) ou `CategorieSaisie.cshtml` (C#).

### 13.1 Diagramme de séquence

```
Navigateur          module.jsp        categorie-saisie.jsp     apresTarif.jsp       UserEJBBean      ClassMAPTable      Oracle
   │                    │                    │                     │                    │                │                │
   │ GET ?but=...saisie │                    │                     │                    │                │                │
   ├───────────────────>│                    │                     │                    │                │                │
   │                    ├── include ────────>│                     │                    │                │                │
   │                    │                    │ new PageInsert(o)   │                    │                │                │
   │                    │                    │ makeFormulaire()    │                    │                │                │
   │<─── HTML form ─────┴────────────────────┘                     │                    │                │                │
   │                                                               │                    │                │                │
   │ POST ?but=apresTarif.jsp  acte=insert&classe=...               │                    │                │                │
   ├──────────────────────────────────────────────────────────────>│                    │                │                │
   │                                                               │ Class.forName()    │                │                │
   │                                                               │ PageInsert         │                │                │
   │                                                               │ getObjectAvecValeur│                │                │
   │                                                               ├─── u.createObject ─>│                │                │
   │                                                               │                    │ controler      │                │
   │                                                               │                    ├───────────────>│                │
   │                                                               │                    │ construirePK   │                │
   │                                                               │                    ├───────────────>│ nextval seq    │
   │                                                               │                    │                ├───────────────>│
   │                                                               │                    │ insertToTable  │                │
   │                                                               │                    │  + historique  │                │
   │                                                               │                    ├───────────────>│ INSERT         │
   │                                                               │                    │                ├───────────────>│
   │                                                               │                    │ commit         │                │
   │                                                               │                    ├───────────────>│ COMMIT         │
   │<─── JS redirect ?but=...fiche&id=CCAT000123 ──────────────────┤                    │                │                │
```

### 13.2 Étape par étape, avec les données

1. **GET `module.jsp?but=cinema/categorie-saisie.jsp`**
   - `module.jsp` vérifie la session, inclut header/menu/footer, puis `<jsp:include page="cinema/categorie-saisie.jsp"/>`.

2. **La page de saisie construit le formulaire**
   ```java
   CinemaCategorie o = new CinemaCategorie();
   PageInsert pi = new PageInsert(o, request, u);
   pi.setLien("module.jsp");
   pi.setApres("cinema/categorie-fiche.jsp");
   pi.getFormu().getChamp("libelle").setLibelle("Libellé");
   pi.preparerDataFormu();
   // HTML : <input name="libelle" .../>
   ```
   Le formulaire contient aussi les champs cachés `acte=insert`, `classe=cinema.CinemaCategorie`, `bute=cinema/categorie-fiche.jsp`.

3. **POST `module.jsp?but=apresTarif.jsp`**
   Corps : `acte=insert&classe=cinema.CinemaCategorie&bute=cinema/categorie-fiche.jsp&libelle=Action`

4. **`apresTarif.jsp`**
   ```java
   classe = "cinema.CinemaCategorie";
   ClassMAPTable t = (ClassMAPTable) Class.forName(classe).newInstance();
   // t.getAttributIDName() == "id" → pas de paramètre "id" → acte reste "insert"

   PageInsert p = new PageInsert(t, request);
   ClassMAPTable f = p.getObjectAvecValeur();
   // f.libelle == "Action" (via setValChamp)

   ClassMAPTable o = (ClassMAPTable) u.createObject(f);
   id = o.getTuppleID();   // "CCAT000123"
   ```

5. **`UserEJBBean.createObject`**
   - Ouvre une connexion, `setAutoCommit(false)`.
   - Vérifie les droits (`ActionRole`).
   - `CreateObject.createObject` : `f.etat = 1`, `f.iduser = REFUSER`.
   - `ClassMAPTable.createObject` : `controler` → `construirePK` → `insertToTableWithHisto`.

6. **`construirePK`**
   - `getMaxSeq("getseq_cinema_categorie")` exécute `select getseq_cinema_categorie.nextval from dual`.
   - `completerInt(6, 123)` → `"000123"`.
   - `id = "CCAT" + "000123"` → `CCAT000123`.

7. **`insertToTableWithHisto`**
   - Crée un `MapHistorique("cinema_categorie", "Insertion par ...", REFUSER, "CCAT000123", c)`.
   - `insertToTable(histo, c)` :
     - `INSERT INTO cinema_categorie (id, libelle, etat, iduser) VALUES (?, ?, ?, ?)`
     - `INSERT INTO historique (idhistorique, datehistorique, heure, objet, action, idutilisateur, refobjet) VALUES (...)`
   - Commit.

8. **Retour**
   - `o.getTuppleID()` → `CCAT000123`.
   - Le JSP émet :
     ```html
     <script>document.location.replace("module.jsp?but=cinema/categorie-fiche.jsp&valeur=CCAT000123&id=CCAT000123");</script>
     ```

9. **GET `module.jsp?but=cinema/categorie-fiche.jsp&id=CCAT000123`**
   - `PageConsulte` fait `getById("CCAT000123", ...)` → `CGenUtil.rechercher`.
   - SQL : `select * from cinema_categorie where 1<2 and id like 'CCAT000123'`.
   - `transformeDataReader` hydrate un `CinemaCategorie`.
   - `makeHtml()` affiche libellé, état, etc.

### 13.3 Le même flux en C#

Fichier `dotnet/war/Pages/Cinema/CategorieSaisie.cshtml` :

```csharp
CinemaCategorie o = new CinemaCategorie();
PageInsert pi = new PageInsert(o, request);
pi.setTitre("Saisie d'une catégorie");
pi.setApres("/cinema/categorie/categorie-fiche");
pi.getFormu().getChamp("libelle")?.setLibelle("Libellé");
pi.preparerDataFormu();
```

```html
<form class="form-shell" method="post" action="/cinema/apresTarif.cshtml">
    <input type="hidden" name="acte" value="insert" />
    <input type="hidden" name="classe" value="cinema.CinemaCategorie" />
    <input type="hidden" name="bute" value="/cinema/categorie/categorie-fiche" />
    @Html.Raw(pi.getFormu().getHtmlInsert())
</form>
```

Fichier `dotnet/war/Pages/Cinema/apresTarif.cshtml` :

```csharp
var form = await Request.ReadFormAsync();
string acte = form["acte"].ToString();
string classe = form["classe"].ToString();
string id = form["id"].ToString();
ClassMAPTable objectToSave = CreateModel(classe);   // switch classe → new ...

using var connection = database.GetConn();
database.commitOFF();

foreach (string key in form.Keys) {                 // HTTP → objet
    if (key is "id" or "acte" or "classe" or "bute" ...) continue;
    PropertyInfo? field = objectToSave.getFieldByName(key);
    if (field != null) objectToSave.setValChamp(field, form[key].ToString());
}

if (acte == "update" || acte == "updateInsert") {
    if (!string.IsNullOrEmpty(id)) objectToSave.setTuppleId(id);
    objectToSave.updateObject("0", connection);
} else objectToSave.createObject("0", connection);

database.valider();                                  // commit
Response.Redirect(string.IsNullOrEmpty(bute) ? "/" : bute);
```

> La différence structurelle : en C# il n'y a **pas** de `Class.forName` (pas de réflexion par nom de classe pour l'instanciation) ; on utilise un `switch` explicite (`CreateModel`). En lecture, la réflexion reste utilisée (`Activator.CreateInstance(e.GetType())`) pour l'hydratation.

---

## 14. SQL réellement généré

### 14.1 INSERT — `insertToTable(Connection)`

```java
INSERT INTO cinema_categorie ( id, libelle, etat, iduser ) VALUES ( ?, ?, ?, ? )
```

Les colonnes proviennent de `ListeColonneTable.getChampBase(this, c)` = **intersection** entre les attributs de la classe et les colonnes réelles de la table. Les valeurs sont bindées par type :

| Type SQL | Setter JDBC |
|---|---|
| `NUMBER(…,0)` / int | `setInt` |
| `NUMBER(…,n)` / double | `setDouble` |
| `VARCHAR2` / `CHAR` | `setString` |
| `DATE` | `setDate` |
| `TIMESTAMP` | `setTimestamp` |

Si la PK est absente, `insertToTable` appelle lui-même `construirePK(cDb)` avant de préparer la requête. Si `iduser` est vide et que l'objet est `ClassEtat`/`ClassUser`, il force `"0"`.

### 14.2 UPDATE — `updateToTable(Connection)`

```java
UPDATE cinema_categorie SET id = ?, libelle = ?, etat = ?, iduser = ? WHERE id = ?
```

La clause `SET` liste **toutes** les colonnes mappées (y compris la PK), et la clause `WHERE` porte sur `getAttributIDName()`.

Variante `updateToTable(apresSet, c)` permet un `SET` libre :

```java
UPDATE cinema_categorie SET etat=9 WHERE id='CCAT000123'
```

### 14.3 DELETE — `deleteToTableWithHisto`

```java
DELETE FROM cinema_categorie WHERE id = 'CCAT000123'
```

Précédée de l'écriture d'un `MapHistorique` de suppression.

### 14.4 SELECT — `CGenUtil.rechercher`

```sql
SELECT * FROM cinema_categorie
WHERE 1<2 AND UPPER(libelle) LIKE UPPER('%Action%')
```

Avec intervalle :

```sql
SELECT * FROM cinema_categorie
WHERE 1<2 AND daty BETWEEN '01/01/2026' AND '31/12/2026'
```

Avec clause libre (`apresWhere`) :

```sql
SELECT * FROM cinema_categorie WHERE 1<2 AND etat = 9 ORDER BY daty DESC
```

Pagination (Java `getDataPage`) :

```sql
SELECT * FROM (
    SELECT dt.*, ROWNUM r FROM (
        SELECT * FROM cinema_categorie WHERE 1<2 ORDER BY daty DESC
    ) dt WHERE ROWNUM <= 40
) WHERE r BETWEEN 21 AND 40
```

### 14.5 Séquence de PK

```sql
SELECT getseq_cinema_categorie.nextval FROM dual
```

Puis composition : `<INDICE_PK>` + `completerInt(<longueur>, nextval)`.

### 14.6 Historique

```sql
INSERT INTO historique
  (idhistorique, datehistorique, heure, objet, action, idutilisateur, refobjet)
VALUES
  ('EX00000042', SYSDATE, '14:32:07', 'cinema_categorie', 'Insertion par 0', 0, 'CCAT000123')
```

Table `HISTORIQUE` (cf. `apj-core-ddl.sql`) :

| Colonne | Type | Rôle |
|---|---|---|
| `IDHISTORIQUE` | `VARCHAR2(20)` | PK (`makePK` avec `EX` + séquence) |
| `DATEHISTORIQUE` | `DATE` | date de l'action |
| `HEURE` | `VARCHAR2(25)` | heure |
| `OBJET` | `VARCHAR2(100)` | classe ou table concernée |
| `ACTION` | `VARCHAR2(50)` | libellé (`Insertion par …`, `update par …`…) |
| `IDUTILISATEUR` | `NUMBER` | `REFUSER` |
| `REFOBJET` | `VARCHAR2(255)` | PK de l'objet touché |

### 14.7 Le cas `nomSequenceDirecte`

Si une entité définit une séquence directe, l'`INSERT` peut utiliser :

```sql
INSERT INTO t ( id, ... ) VALUES ( 'CCAT'||getseq_cinema_categorie.nextval, ... )
```

La PK est alors générée par Oracle lui-même, et `getTuppleID()` est relu après l'insert.

---

## 15. Transactions et historique

### 15.1 Transaction

En Java, `UserEJBBean` gère **une transaction par appel public** :

```java
Connection c = new UtilDB().GetConn();
c.setAutoCommit(false);
try {
    Object ob = createObject(o, c);  // peut insérer mère + filles
    c.commit();
    return ob;
} catch (Exception ex) {
    c.rollback();
    throw ex;
} finally {
    c.close();
}
```

Conséquences :
- une insertion mère + filles est **atomique** ;
- une erreur de validation (`ValidationException`) ou SQL provoque un rollback complet ;
- les surcharges acceptant une `Connection` permettent de **regrouper plusieurs objets** dans une même transaction.

En C#, `commitOFF()` / `valider()` / `annuler()` jouent le même rôle, et `ActiveTransactions` rattache la transaction aux commandes.

### 15.2 Historique

Chaque écriture passe par une variante « withHisto » :

| Opération | Méthode | Historique |
|---|---|---|
| insertion | `insertToTableWithHisto` | `MapHistorique` + `HistoInsert` si indexable |
| modification | `updateToTableWithHisto` | `MapHistorique` + éventuel `Historique_valeur` |
| suppression | `deleteToTableWithHisto` | `MapHistorique` |

Le champ `actionValidation` de `ClassEtat` permet de distinguer une modification normale d'une validation (`"Validation"`).

---

## 16. Sécurité, rôles et utilisateur

### 16.1 Authentification Java

1. `index.jsp` (page de login) poste login/mot de passe.
2. `UserEJBBean.testLogin(login, pass, interim, service)` vérifie dans `UTILISATEUR`.
3. La session stocke `u` (`UserEJB`), donc `getUser()` (`MapUtilisateur`) et `getActionRole()`.
4. `security-login.jsp` bloque toute page sans `session.getAttribute("u")`.

### 16.2 Authentification C#

Fichier `dotnet/war/Pages/Auth/Login.cshtml.cs` :

```csharp
UserEJBBean userEJB = new();
userEJB.testLogin(Login, Password, null, null);
MapUtilisateur user = userEJB.getUser();

List<Claim> claims = new()
{
    new Claim(ClaimTypes.NameIdentifier, user.getTuppleID()),
    new Claim(ClaimTypes.Name, user.getLoginuser()),
    ...
};
await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
    new ClaimsPrincipal(identity));
```

Puis `UserEJBBean.fromClaims(principal, connection)` reconstruit l'utilisateur et ses rôles à chaque requête. Le cookie `Akoho.Cinema.Auth` remplace la session `u`.

### 16.3 Rôle du rang

- `getRang()` : niveau hiérarchique de l'utilisateur.
- `ActionRole.roleminimum` : rang minimal pour l'action.
- `ConstanteUser.getRangDG()` : au-delà, l'utilisateur est « tout-puissant » (`estAutorise` renvoie `true`).
- `u.getRang() < 1` : refus immédiat (`ERREUR DE DROIT`).

### 16.4 Par défaut (sans login)

En C#, `UserEJBBean.CreateDefaultUser()` fournit un utilisateur technique tant qu'aucun login n'est effectué :

```csharp
user.setRefuser("0");
user.setLoginuser("cinema");
user.setNomuser("Cinema");
user.setIdrole("dg");
user.setRang(9);
user.setAdruser("*");
```

C'est ce qui a permis de faire fonctionner les écrans avant la mise en place du login. Désormais, le cookie d'authentification est la voie normale.

---

## 17. Le portage C# (Razor)

### 17.1 Hôte ASP.NET Core

Fichier `dotnet/war/Program.cs` :

```csharp
builder.Services.AddRazorPages(options => {
    options.Conventions.AuthorizeFolder("/");
    options.Conventions.AllowAnonymousToPage("/Auth/Login");
    options.Conventions.ConfigureFilter(new IgnoreAntiforgeryTokenAttribute());
});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => { options.LoginPath = "/login"; ... });
...
UtilDB.ConnectionFactory = () => new OracleConnection(oracleConnection);
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
```

Points de parité importants :
- `AuthorizeFolder` remplace `security-login.jsp` ;
- `IgnoreAntiforgeryToken` est nécessaire car les JSP n'utilisent pas de jeton CSRF et les formulaires sont générés par le framework ;
- `MapRazorPages` expose `/module.jsp` grâce à `@page "/module.jsp"` dans `Module.cshtml`.

### 17.2 Le layout

Fichier `dotnet/war/Pages/_Layout.cshtml` reproduit `module.jsp` :
- `<head>` : CSS du thème, JS APJ (`champcalcul`, `champdate`, `champautocomplete`, `addLine`, `moreAction`) ;
- sidebar bleue + menu (`MenuDynamique`) ;
- zone de contenu `@RenderBody()` ;
- footer.

Les pages Razor peuvent être **complètes** (avec `<section>`) ou **partielles** (juste le contenu). `Module.cshtml` utilise `Html.PartialAsync`, donc les pages cinéma sont écrites comme des partials.

### 17.3 Le dispatcher C#

`Module.cshtml` traduit le `but` JSP en nom de page C# :

| `but` | Page |
|---|---|
| `cinema/categorie-saisie.jsp` | `CategorieSaisie` |
| `cinema/categorie-fiche.jsp` | `CategorieFiche` |
| `cinema/categorie-liste.jsp` | `CategorieListe` |
| `cinema/film-saisie.jsp` | `FilmSaisie` |
| `cinema/reservation-det.jsp` | `ReservationDetails` (cas particulier) |
| `cinema/apresTarif.jsp` | `apresTarif` |
| `cinema/apresMultiple.jsp` | `apresMultiple` |

### 17.4 Le contrôleur `apresTarif` C#

Il est volontairement **plus simple** que la version Java (sous-ensemble cinéma) :

- `CreateModel(classe)` : `switch` explicite (pas de `Class.forName`) ;
- boucle sur les champs du formulaire → `setValChamp` ;
- `createObject` / `updateObject` / `deleteToTableWithHisto` ;
- `database.valider()` puis `Response.Redirect(bute)`.

Il ne couvre pas encore les actes `valider`, `annuler`, `dupliquer`, etc. (voir §20).

### 17.5 Autocomplétion

- JS : `dotnet/war/wwwroot/apjplugins/champautocomplete.js` (port de Java).
- Endpoint : `GET /autocomplete` défini dans `Program.cs`.
- Logique : `web.servlet.AutoComplete.getContenu(...)` (ou `getContenuPrecis`, `getContenuPropre`) renvoie du JSON.
- Paramètres : `libelle`, `nomTable`, `classe`, `colFiltre`, `valeur`, `affiche`, `champRetour`, `ac_Where`, `useMotcle`, `isPrecis`, `isPropre`.

### 17.6 Différences techniques notables

| Sujet | Java | C# |
|---|---|---|
| Connexion | JNDI / DriverManager | `UtilDB.ConnectionFactory` (OracleConnection) |
| Placeholders SQL | `?` | `?` convertis en `:0`, `:1` par `OraclePlaceholderCommand` |
| Dispatch page | `jsp:include` | `Html.PartialAsync` |
| Instanciation par nom | `Class.forName(...).newInstance()` | `switch` / `Activator.CreateInstance(Type)` |
| Session | `HttpSession` | Cookie d'authentification + `ClaimsPrincipal` |
| Configuration | `PropertiesLoader` | `IConfiguration` + variables d'environnement |

---

## 18. Tableau de correspondance Java ↔ C#

| Concept / classe | Java | C# porté |
|---|---|---|
| Socle CRUD | `bean/ClassMAPTable.java` | `ApjCore/Entities/ClassMAPTable.cs` |
| Utilisateur | `bean/ClassUser.java` | `ApjCore/Entities/ClassUser.cs` |
| État / visa | `bean/ClassEtat.java` | `ApjCore/Entities/ClassEtat.cs` |
| Mère | `bean/ClassMere.java` | `ApjCore/Entities/ClassMere.cs` |
| Fille | `bean/ClassFille.java` | `ApjCore/Entities/ClassFille.cs` |
| Table de référence | `bean/TypeObjet.java` | `ApjCore/Entities/TypeObjet.cs` |
| Recherche / hydratation | `bean/CGenUtil.java` | `ApjCore/Entities/CGenUtil.cs` |
| Réflexion colonnes | `bean/ListeColonneTable.java` | `ApjCore/Entities/ListeColonneTable.cs` |
| Historique | `historique/MapHistorique.java` | `ApjCore/History/MapHistorique.cs` |
| Utilisateur connecté | `historique/MapUtilisateur.java` | `ApjCore/History/MapUtilisateur.cs` |
| Connexion | `utilitaire/UtilDB.java` | `ApjCore/Utilities/UtilDB.cs` |
| Page | `affichage/Page.java` | `ApjCore/Affichage/Page.cs` |
| Formulaire saisie | `affichage/PageInsert.java` | `ApjCore/Affichage/PageInsert.cs` |
| Formulaire multiple | `affichage/PageInsertMultiple.java` | `ApjCore/Affichage/PageInsertMultiple.cs` |
| Fiche | `affichage/PageConsulte.java` | `ApjCore/Affichage/PageConsulte.cs` |
| Liste / recherche | `affichage/PageRecherche.java` | `ApjCore/Affichage/PageRecherche.cs` |
| Formulaire HTML | `affichage/Formulaire.java` | `ApjCore/Affichage/Formulaire.cs` |
| Champ HTML | `affichage/Champ.java` | `ApjCore/Affichage/Champ.cs` |
| Service utilisateur | `user/UserEJB.java` | `dotnet/ejb/User/UserEJB.cs` |
| Implémentation | `user/UserEJBBean.java` | `dotnet/ejb/User/UserEJBBean.cs` |
| Helper création | `user/CreateObject.java` | `dotnet/ejb/User/CreateObject.cs` |
| Helper modification | `user/UpdateObject.java` | `dotnet/ejb/User/UpdateObject.cs` |
| Helper validation | `user/ValiderObject.java` | `dotnet/ejb/User/ValiderObject.cs` |
| Droits | `utilisateur/ActionRole.java` | `dotnet/ejb/User/ActionRole.cs` |
| Dispatcher | `module.jsp` | `Pages/Module.cshtml` |
| Gabarit | `module.jsp` + `elements/*` | `Pages/_Layout.cshtml` |
| Garde auth | `security-login.jsp` | `AuthorizeFolder` + cookie |
| Contrôleur écriture | `apresTarif.jsp` | `Pages/Cinema/apresTarif.cshtml` |
| Contrôleur multi | `apresMultiple.jsp` | `Pages/Cinema/apresMultiple.cshtml` |
| Entité cinéma | `cinema/*.java` | `dotnet/ejb/Models/Cinema*.cs` |

---

## 19. Correspondance des URLs et des paramètres

### 19.1 URLs Java

| URL | Effet |
|---|---|
| `module.jsp` | page d'accueil (index) |
| `module.jsp?but=cinema/categorie-saisie.jsp` | formulaire de saisie |
| `module.jsp?but=cinema/categorie-fiche.jsp&id=CCAT000123` | fiche |
| `module.jsp?but=cinema/categorie-liste.jsp` | liste |
| `module.jsp?but=apresTarif.jsp` (POST) | écriture |
| `module.jsp?but=apresMultiple.jsp` (POST) | écriture multi-lignes |
| `module.jsp?idmenu=...` | mémorise le menu courant en session |

### 19.2 URLs C#

| URL | Effet |
|---|---|
| `/` | accueil |
| `/module.jsp?but=cinema/categorie-saisie.jsp` | même dispatcher qu'en Java |
| `/cinema/categorie/categorie-saisie` | route directe (si déclarée) |
| `/cinema/apresTarif.cshtml` (POST) | écriture |
| `/cinema/apresMultiple.cshtml` (POST) | écriture multi-lignes |
| `/login` | page de connexion |
| `/logout` (POST) | déconnexion |
| `/autocomplete?...` | autocomplétion JSON |

### 19.3 Paramètres d'un formulaire de saisie

| Paramètre | Rôle | Exemple |
|---|---|---|
| `acte` | opération | `insert`, `update`, `delete`, `valider` |
| `classe` | classe Java/C# à instancier | `cinema.CinemaCategorie` |
| `bute` | page de retour | `cinema/categorie-fiche.jsp` |
| `nomtable` | force la table | `cinema_categorie` |
| `id` | PK | `CCAT000123` |
| `type` | type de bouton | `3` |
| `action` | action métier (insertWithAction) | `...` |
| `acteDetail` | état nommé (custom) | `...` |
| `rajoutLien` | params à conserver (séparés par `-`) | `idmere-idprogramme` |
| `champReturn` | champ retour (popup) | `...` |
| `champUrl` | URL popup | `...` |

---

## 20. Différences assumées et limites du portage

Ces écarts sont **volontaires** et documentés dans le code C# :

1. **Pas de JNDI** : `UtilDB.ConnectionFactory` injecte la connexion Oracle. Le code lit `CINEMA_ORACLE_CONNECTION_STRING` ou `ConnectionStrings:CinemaOracle`.
2. **Pas de `Class.forName` par nom** dans `apresTarif` C# : un `switch` (`CreateModel`) limite les classes autorisées. C'est plus sûr mais moins générique.
3. **Antiforgery désactivé** : parité avec les JSP ; à réactiver si l'application est exposée publiquement.
4. **Contrôleur d'écriture volontairement réduit** : le C# implémente `insert`, `update`, `updateInsert`, `delete`. Les actes `valider`, `annuler`, `dupliquer`, `payer`, `cloturer`, `custom`, etc. existent dans `UserEJBBean` mais ne sont pas tous branchés dans `apresTarif.cshtml`.
5. **Sous-ensemble cinéma de `UserEJB`** : l'interface C# expose les méthodes utiles aux écrans cinéma + `ActionRole`, `CreateObject`, `ValiderObject`, pas les 4000 lignes de la version Java.
6. **Pas d'`OraclePlaceholderCommand` en lecture** : les `SELECT` générés n'ont pas de paramètres (valeurs concaténées via `makeWhere`), donc pas de conversion `?` nécessaire.
7. **Historique** : `MapHistorique` est porté ; les variantes `HistoInsert`, `Historique_valeur` existent mais ne sont pas toutes sollicitées par les écrans cinéma.
8. **Pas de `TransactionContext`** : la transaction est portée par la `DbConnection` et `ActiveTransactions`, plus simple que l'ancien `TransactionContext` (supprimé volontairement).

---

## 21. Glossaire

| Terme | Définition |
|---|---|
| **APJ** | Framework de gestion de données basé sur le mapping objet ↔ table et la réflexion. |
| **Bean** | Classe représentant une table (hérite de `ClassMAPTable`). |
| **`nomTable`** | Nom de la table d'écriture associée au bean. |
| **`nomTableSelect`** | Table/vue de lecture (permet de lire une vue tout en écrivant dans la table). |
| **`tuppleID`** | Valeur de la clé primaire d'un enregistrement (terme APJ). |
| **`attributIDName`** | Nom de l'attribut qui porte la PK. |
| **`INDICE_PK`** | Préfixe textuel de la PK (ex. `CCAT`, `CTG`, `ACT`). |
| **`makePK`** | Fabrique de clé primaire à partir d'une séquence Oracle. |
| **`construirePK`** | Affecte `makePK()` à l'attribut PK. |
| **`controler`** | Hook de validation avant insertion. |
| **`controlerUpdate`** | Hook de validation avant modification. |
| **`withHisto`** | Variante d'écriture qui journalise dans `HISTORIQUE`. |
| **`etat`** | État d'un objet (`ClassEtat`) : 1 créé, 11 validé, 0 annulé, 9 clôturé, 40 payé… |
| **`viser`** | Validation hiérarchique (visa) avec contrôle des rôles. |
| **`ActionRole`** | Règle de droit : action + table + rang + direction. |
| **`MapUtilisateur`** | Bean de l'utilisateur connecté (`UTILISATEUR`). |
| **`PageInsert`** | Générateur de formulaire d'insertion/modification. |
| **`PageConsulte`** | Générateur de fiche de consultation. |
| **`PageRecherche`** | Générateur de liste + critères + pagination. |
| **`apresTarif.jsp`** | Contrôleur d'écriture mono-objet. |
| **`apresMultiple.jsp`** | Contrôleur d'écriture multi-lignes. |
| **`but`** | Paramètre désignant la page à inclure dans `module.jsp`. |
| **`bute`** | Paramètre désignant la page de retour après une écriture. |
| **`classe`** | Nom complet de la classe à instancier par réflexion. |
| **`acte`** | Opération demandée (`insert`, `update`, `delete`, `valider`…). |

---

## Annexe A — Carte mentale d'une écriture

```
Formulaire HTML
   │  name="libelle" value="Action"
   ▼
apresTarif.jsp
   ├─ classe=cinema.CinemaCategorie → Class.forName → objet vide
   ├─ acte=insert
   ├─ PageInsert.getObjectAvecValeur()
   │      └─ request.getParameter("libelle") → base.setValChamp("libelle")
   ▼
u.createObject(f)
   ├─ UtilDB.GetConn() + setAutoCommit(false)
   ├─ ActionRole.estAutorise("insert", f)
   ├─ CreateObject.createObject
   │      ├─ f.etat = 1
   │      ├─ f.iduser = REFUSER
   │      └─ ClassMAPTable.createObject
   │             ├─ controler(c)
   │             ├─ construirePK(c) → SELECT seq.nextval → "CCAT000123"
   │             ├─ insertToTableWithHisto
   │             │     ├─ MapHistorique(...).insertToTable  → INSERT INTO historique
   │             │     └─ insertToTable                      → INSERT INTO cinema_categorie
   │             └─ fichierUploadInsert (si pièces jointes)
   └─ c.commit()
   ▼
o.getTuppleID() = "CCAT000123"
   ▼
<script>document.location.replace("module.jsp?but=...fiche.jsp&id=CCAT000123")</script>
```

---

## Annexe B — Fichiers de référence à lire

| Sujet | Fichier Java | Fichier C# |
|---|---|---|
| Dispatcher | `arbiochem-war/web/pages/module.jsp` | `dotnet/war/Pages/Module.cshtml` |
| Contrôleur écriture | `arbiochem-war/web/pages/apresTarif.jsp` | `dotnet/war/Pages/Cinema/apresTarif.cshtml` |
| Contrôleur multi | `arbiochem-war/web/pages/apresMultiple.jsp` | `dotnet/war/Pages/Cinema/apresMultiple.cshtml` |
| Socle CRUD | `docs/framework/apj-core/bean/ClassMAPTable.java` | `docs/framework/csharp/NET/src/ApjCore/Entities/ClassMAPTable.cs` |
| État / visa | `docs/framework/apj-core/bean/ClassEtat.java` | `docs/framework/csharp/NET/src/ApjCore/Entities/ClassEtat.cs` |
| Mère/Fille | `docs/framework/apj-core/bean/ClassMere.java` | `docs/framework/csharp/NET/src/ApjCore/Entities/ClassMere.cs` |
| Recherche | `docs/framework/apj-core/bean/CGenUtil.java` | `docs/framework/csharp/NET/src/ApjCore/Entities/CGenUtil.cs` |
| Réflexion | `docs/framework/apj-core/bean/ListeColonneTable.java` | `docs/framework/csharp/NET/src/ApjCore/Entities/ListeColonneTable.cs` |
| Connexion | `docs/framework/apj-core/utilitaire/UtilDB.java` | `docs/framework/csharp/NET/src/ApjCore/Utilities/UtilDB.cs` |
| Affichage | `docs/framework/apj-core/affichage/Page*.java` | `docs/framework/csharp/NET/src/ApjCore/Affichage/Page*.cs` |
| EJB | `arbiochem-ejb/src/java/user/UserEJBBean.java` | `dotnet/ejb/User/UserEJBBean.cs` |
| Helpers | `arbiochem-ejb/src/java/user/CreateObject.java` etc. | `dotnet/ejb/User/CreateObject.cs` etc. |
| Droits | `docs/framework/apj-core2/utilisateur/ActionRole.java` | `dotnet/ejb/User/ActionRole.cs` |
| Utilisateur | `docs/framework/apj-core/historique/MapUtilisateur.java` | `docs/framework/csharp/NET/src/ApjCore/History/MapUtilisateur.cs` |
| Hôte web | `arbiochem-war/web/WEB-INF/web.xml` | `dotnet/war/Program.cs` |
| Schéma technique | `apj-core-ddl.sql`, `apj.sql` | idem (même base Oracle) |

---

*Fin du document.*
