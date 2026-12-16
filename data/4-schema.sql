-- ============================================================================
-- PROJET COMMUNE — Script SQL complet
-- Colonnes : minuscules, sans underscore
-- Tables : MAJUSCULES avec underscore (convention framework)
-- ETAT + IDUSER : uniquement sur ACTE (ClassMere) et ACTE_PERSONNE (ClassFille)
-- ============================================================================

-- ============================================================================
-- 1. GÉOGRAPHIE
--    GEOJSON est un CLOB et non un type JSON : Oracle 11g ne connaît ni
--    IS JSON ni les contraintes JSON. La validité du GeoJSON est donc
--    contrôlée côté serveur par commune.GeoJson.Validate avant écriture.
-- ============================================================================
CREATE TABLE COMMUNE (
  id       VARCHAR2(50)  PRIMARY KEY,
  nom      VARCHAR2(255) NOT NULL,
  geojson  CLOB
);

CREATE TABLE FOKONTANY (
  id         VARCHAR2(50)  PRIMARY KEY,
  idcommune  VARCHAR2(50)  NOT NULL REFERENCES COMMUNE(id),
  nom        VARCHAR2(255) NOT NULL,
  geojson    CLOB
);

CREATE TABLE LOGEMENT (
  id           VARCHAR2(50)  PRIMARY KEY,
  idfokontany  VARCHAR2(50)  NOT NULL REFERENCES FOKONTANY(id),
  nom          VARCHAR2(255),
  longitude    NUMBER(10,7),
  latitude     NUMBER(10,7),
  CONSTRAINT LOGEMENT_LON_CK CHECK (longitude BETWEEN -180 AND 180),
  CONSTRAINT LOGEMENT_LAT_CK CHECK (latitude  BETWEEN  -90 AND  90)
);

-- ============================================================================
-- 2. PERSONNES
-- ============================================================================
CREATE TABLE SEXE (
  id       VARCHAR2(50) PRIMARY KEY,
  libelle  VARCHAR2(50) NOT NULL
);

CREATE TABLE PERSONNE (
  id              VARCHAR2(50)  PRIMARY KEY,
  nom             VARCHAR2(255) NOT NULL,
  prenom          VARCHAR2(255),
  idsexe          VARCHAR2(50)  NOT NULL REFERENCES SEXE(id),
  datenaissance   DATE          NOT NULL,
  lieunaissance   VARCHAR2(255),
  idpere          VARCHAR2(50)  REFERENCES PERSONNE(id),
  idmere          VARCHAR2(50)  REFERENCES PERSONNE(id),
  datedeces       DATE,
  CONSTRAINT PERS_DECES_CK  CHECK (datedeces IS NULL OR datedeces >= datenaissance),
  CONSTRAINT PERS_PERE_CK   CHECK (idpere IS NULL OR idpere <> id),
  CONSTRAINT PERS_MERE_CK   CHECK (idmere IS NULL OR idmere <> id),
  CONSTRAINT PERS_PARENT_CK CHECK (idpere IS NULL OR idmere IS NULL OR idpere <> idmere)
);

-- ============================================================================
-- 3. CATALOGUE DES ACTES
--    TYPE_ACTE.ID = code stable : NAISSANCE, DECES, MARIAGE, DIVORCE,
--    RESIDENCE, CERTIFICATION, LEGALISATION, DEMENAGEMENT, CIN, AUTRE
CREATE TABLE TYPE_ACTE (
  id                        VARCHAR2(30)  PRIMARY KEY,
  nom                       VARCHAR2(255) NOT NULL,
  operation                 VARCHAR2(30)  NOT NULL,
  prix                      NUMBER(12,2)  DEFAULT 0 NOT NULL,
  dureevaliditemois         NUMBER(4),
  personnesmin              NUMBER(2)     DEFAULT 1 NOT NULL,
  personnesmax              NUMBER(2),
  ageminimum                NUMBER(3),
  ciblepossible             NUMBER(1)     DEFAULT 0 NOT NULL,
  CONSTRAINT typeacte_operation_ck CHECK (operation IN
    ('NAISSANCE','DECES','MARIAGE','DIVORCE','RESIDENCE','CERTIFICATION','LEGALISATION','DEMENAGEMENT','CIN','AUTRE')),
  CONSTRAINT typeacte_prix_ck  CHECK (prix >= 0),
  CONSTRAINT typeacte_pers_ck  CHECK (personnesmin >= 1 AND (personnesmax IS NULL OR personnesmax >= personnesmin)),
  CONSTRAINT typeacte_age_ck   CHECK (ageminimum IS NULL OR ageminimum > 0),
  CONSTRAINT typeacte_flags_ck CHECK (ciblepossible IN (0,1))
);

-- Champs spécifiques d'un type d'acte. Le serveur décide, à partir de ces
-- lignes, quels champs sont rendus, acceptés ou effacés.
CREATE TABLE TYPE_ACTE_CHAMP (
  id            VARCHAR2(50) PRIMARY KEY,
  idtypeacte    VARCHAR2(30) NOT NULL REFERENCES TYPE_ACTE(id),
  nomchamp      VARCHAR2(50) NOT NULL,
  obligatoire   NUMBER(1)    DEFAULT 0 NOT NULL,
  CONSTRAINT TYPECHAMP_UK UNIQUE (idtypeacte, nomchamp),
  CONSTRAINT TYPECHAMP_NOM_CK CHECK (nomchamp IN
    ('dateevenement','idlogement','idacteprecedent','idactecible','designation')),
  CONSTRAINT TYPECHAMP_OBL_CK CHECK (obligatoire IN (0,1))
);

CREATE TABLE TYPE_ACTE_NECESSAIRE (
  id            VARCHAR2(50) PRIMARY KEY,
  idtypemere    VARCHAR2(30) NOT NULL REFERENCES TYPE_ACTE(id),
  idtyperequis  VARCHAR2(30) NOT NULL REFERENCES TYPE_ACTE(id),
  CONSTRAINT TYPENEC_UK UNIQUE (idtypemere, idtyperequis),
  CONSTRAINT TYPENEC_CK CHECK (idtypemere <> idtyperequis)
);

-- ============================================================================
-- 4. ACTES  (ClassMere → etat + iduser)
-- ============================================================================
CREATE TABLE ACTE (
  id               VARCHAR2(50)  PRIMARY KEY,
  idtypeacte       VARCHAR2(30)  NOT NULL REFERENCES TYPE_ACTE(id),
  idcommune        VARCHAR2(50)  NOT NULL REFERENCES COMMUNE(id),
  iddemandeur      VARCHAR2(50)  NOT NULL REFERENCES PERSONNE(id),
  dateacte         DATE          NOT NULL,
  dateevenement    DATE,
  idlogement       VARCHAR2(50)  REFERENCES LOGEMENT(id),
  montant          NUMBER(12,2)  DEFAULT 0 NOT NULL,
  etat             NUMBER(2)     DEFAULT 1 NOT NULL,
  dateexpiration   DATE,
  idacteprecedent  VARCHAR2(50)  REFERENCES ACTE(id),   -- chaîne de renouvellement (CIN)
  idactecible      VARCHAR2(50)  REFERENCES ACTE(id),   -- acte certifié ou légalisé
  designation      VARCHAR2(255),
  iduser           VARCHAR2(50)  DEFAULT '0',
  CONSTRAINT acte_montant_ck CHECK (montant >= 0),
  CONSTRAINT acte_prec_ck    CHECK (idacteprecedent IS NULL OR idacteprecedent <> id),
  CONSTRAINT acte_cible_ck   CHECK (idactecible IS NULL OR idactecible <> id),
  CONSTRAINT acte_expir_ck   CHECK (dateexpiration IS NULL OR dateexpiration >= dateacte),
  CONSTRAINT acte_evt_ck     CHECK (dateevenement IS NULL OR dateevenement <= dateacte)
);
CREATE INDEX acte_cible_idx ON ACTE (idactecible);

-- ACTE_PERSONNE  (ClassFille → etat + iduser)
CREATE TABLE ACTE_PERSONNE (
  id           VARCHAR2(50) PRIMARY KEY,
  idacte       VARCHAR2(50) NOT NULL REFERENCES ACTE(id),
  idpersonne   VARCHAR2(50) NOT NULL REFERENCES PERSONNE(id),
  etat         NUMBER(2)    DEFAULT 1 NOT NULL,
  iduser       VARCHAR2(50) DEFAULT '0',
  CONSTRAINT ACTEPERS_UK UNIQUE (idacte, idpersonne)
);

-- ============================================================================
-- 5. ÉTATS QUI DURENT
-- ============================================================================
CREATE TABLE RESIDENCE (
  id           VARCHAR2(50) PRIMARY KEY,
  idpersonne   VARCHAR2(50) NOT NULL REFERENCES PERSONNE(id),
  idlogement   VARCHAR2(50) NOT NULL REFERENCES LOGEMENT(id),
  datedebut    DATE         NOT NULL,
  datefin      DATE,
  idactedebut  VARCHAR2(50) REFERENCES ACTE(id),
  CONSTRAINT RESID_PERS_DATE_UK UNIQUE (idpersonne, datedebut),
  CONSTRAINT RESID_PERIODE_CK CHECK (datefin IS NULL OR datefin >= datedebut)
);

CREATE TABLE MARIAGE (
  id            VARCHAR2(50) PRIMARY KEY,
  idconjoint1   VARCHAR2(50) NOT NULL REFERENCES PERSONNE(id),
  idconjoint2   VARCHAR2(50) NOT NULL REFERENCES PERSONNE(id),
  datedebut     DATE         NOT NULL,
  idactedebut   VARCHAR2(50) REFERENCES ACTE(id),
  idactefin     VARCHAR2(50) REFERENCES ACTE(id),
  CONSTRAINT MARIAGE_DIFF_CK  CHECK (idconjoint1 <> idconjoint2),
  CONSTRAINT MARIAGE_ACTES_CK CHECK (idactefin IS NULL OR idactefin <> idactedebut)
);
CREATE UNIQUE INDEX MARIAGE_OUVERT1_UK
  ON MARIAGE (CASE WHEN idactefin IS NULL THEN idconjoint1 END);
CREATE UNIQUE INDEX MARIAGE_OUVERT2_UK
  ON MARIAGE (CASE WHEN idactefin IS NULL THEN idconjoint2 END);

-- ============================================================================
-- 6. INDEX SUR LES CLÉS ÉTRANGÈRES
-- ============================================================================
CREATE INDEX FOKONTANY_COM_IDX   ON FOKONTANY (idcommune);
CREATE INDEX LOGEMENT_FOK_IDX    ON LOGEMENT (idfokontany);
CREATE INDEX PERSONNE_PERE_IDX   ON PERSONNE (idpere);
CREATE INDEX PERSONNE_MERE_IDX   ON PERSONNE (idmere);
CREATE INDEX ACTE_DEMANDEUR_IDX  ON ACTE (iddemandeur);
CREATE INDEX ACTE_TYPE_IDX       ON ACTE (idtypeacte);
CREATE INDEX ACTE_COMMUNE_DT_IDX ON ACTE (idcommune, dateacte);
CREATE INDEX ACTEPERS_PERS_IDX   ON ACTE_PERSONNE (idpersonne);
CREATE INDEX RESID_LOG_IDX       ON RESIDENCE (idlogement);
CREATE INDEX MARIAGE_C1_IDX      ON MARIAGE (idconjoint1);
CREATE INDEX MARIAGE_C2_IDX      ON MARIAGE (idconjoint2);

-- ============================================================================
-- 7. VUES
-- ============================================================================
CREATE OR REPLACE VIEW RESIDENCE_ACTUELLE AS
SELECT r.id, r.idpersonne, r.idlogement, r.datedebut, r.datefin, r.idactedebut,
       p.nom, p.prenom, p.nom || ' ' || p.prenom AS personne
FROM RESIDENCE r
JOIN PERSONNE p ON p.id = r.idpersonne
WHERE p.datedeces IS NULL
  AND r.datefin IS NULL;

CREATE OR REPLACE VIEW PERSONNE_LIB AS
SELECT p.id, p.nom, p.prenom, p.nom || ' ' || p.prenom AS nomcomplet, p.idsexe, s.libelle AS sexelib,
       p.datenaissance, p.lieunaissance, p.idpere, p.idmere, p.datedeces,
       CASE WHEN p.datedeces IS NULL THEN 'Vivant' ELSE 'Decede' END AS statutlib,
      r.idlogement, l.nom AS logementlib, l.longitude, l.latitude,
      l.idfokontany, f.nom AS fokontanylib,
       f.idcommune, c.nom AS communelib
FROM PERSONNE p JOIN SEXE s ON s.id = p.idsexe
LEFT JOIN RESIDENCE_ACTUELLE r ON r.idpersonne = p.id
LEFT JOIN LOGEMENT l ON l.id = r.idlogement
LEFT JOIN FOKONTANY f ON f.id = l.idfokontany
LEFT JOIN COMMUNE c ON c.id = f.idcommune;

CREATE OR REPLACE VIEW COMMUNE_LIB AS
SELECT c.id, c.nom
FROM COMMUNE c;

CREATE OR REPLACE VIEW FOKONTANY_LIB AS
SELECT f.id, f.idcommune, f.nom, c.nom AS communelib,
       (SELECT COUNT(*) FROM logement l WHERE l.idfokontany = f.id) AS nombrelogements
FROM FOKONTANY f JOIN COMMUNE c ON c.id = f.idcommune;

CREATE OR REPLACE VIEW LOGEMENT_LIB AS
SELECT l.id, l.idfokontany, l.nom, l.longitude, l.latitude,
       f.nom AS fokontanylib, f.idcommune, c.nom AS communelib,
       (SELECT COUNT(*) FROM residence_actuelle r WHERE r.idlogement = l.id) AS nombrepersonnes
FROM LOGEMENT l
JOIN FOKONTANY f ON f.id = l.idfokontany
JOIN COMMUNE c ON c.id = f.idcommune;

CREATE OR REPLACE VIEW RESIDENCE_LIB AS
SELECT r.id, r.idpersonne, p.nom, p.prenom,
       p.nom || ' ' || p.prenom AS personne,
       r.idlogement, l.nom AS logementlib,
       l.idfokontany, f.nom AS fokontanylib, f.idcommune, c.nom AS communelib,
       l.longitude, l.latitude, r.datedebut, r.datefin,
       r.idactedebut, t.nom AS typeactelib
FROM residence r
JOIN personne p ON p.id = r.idpersonne
JOIN logement l ON l.id = r.idlogement
JOIN fokontany f ON f.id = l.idfokontany
JOIN commune c ON c.id = f.idcommune
LEFT JOIN acte a ON a.id = r.idactedebut
LEFT JOIN type_acte t ON t.id = a.idtypeacte;

CREATE OR REPLACE VIEW ACTE_PERSONNE_LIB AS
SELECT ap.id, ap.idpersonne, a.id AS idacte, a.idtypeacte, t.nom AS typeactelib,
       a.dateacte, a.montant, a.etat, a.iddemandeur,
       d.nom || ' ' || d.prenom AS demandeurlib, c.nom AS communelib,
       CASE a.etat
         WHEN 1 THEN 'Cree'
         WHEN 11 THEN 'Vise'
         WHEN 0 THEN 'Annule'
         ELSE 'Etat ' || a.etat
       END AS etatlib
FROM acte_personne ap
JOIN acte a ON a.id = ap.idacte
JOIN type_acte t ON t.id = a.idtypeacte
JOIN commune c ON c.id = a.idcommune
JOIN personne d ON d.id = a.iddemandeur;

CREATE OR REPLACE VIEW FAMILLE_LIB AS
SELECT x.idpersonne || ':' || x.idmembre || ':' || x.lien AS id,
       x.idpersonne, x.idmembre, x.lien,
       m.nom || ' ' || m.prenom AS membrelib, m.datenaissance, m.datedeces,
       m.idlogement
FROM (
  SELECT idconjoint1 AS idpersonne, idconjoint2 AS idmembre, 'CONJOINT' AS lien
  FROM mariage WHERE idactefin IS NULL
  UNION ALL
  SELECT idconjoint2, idconjoint1, 'CONJOINT'
  FROM mariage WHERE idactefin IS NULL
  UNION ALL
  SELECT idpere, id, 'ENFANT' FROM personne WHERE idpere IS NOT NULL
  UNION ALL
  SELECT idmere, id, 'ENFANT' FROM personne WHERE idmere IS NOT NULL
) x
JOIN personne_lib m ON m.id = x.idmembre;

CREATE OR REPLACE VIEW ACTE_LIB AS
SELECT a.*, t.nom AS typeactelib, c.nom AS communelib,
       d.nom || ' ' || d.prenom AS demandeurlib,
       CASE a.etat
         WHEN 1  THEN 'Cree'
         WHEN 11 THEN 'Vise'
         WHEN 0  THEN 'Annule'
         ELSE 'Etat ' || a.etat
       END AS etatlib
FROM ACTE a JOIN TYPE_ACTE t ON t.id = a.idtypeacte
JOIN COMMUNE c ON c.id = a.idcommune
JOIN PERSONNE d ON d.id = a.iddemandeur;

CREATE OR REPLACE VIEW RECETTE_ACTE AS
SELECT a.idcommune, c.nom AS communelib, a.idtypeacte, t.nom AS typelib, TRUNC(a.dateacte) AS jour,
       COUNT(*) AS nb, SUM(a.montant) AS montant
FROM ACTE a JOIN COMMUNE c ON c.id = a.idcommune
JOIN TYPE_ACTE t ON t.id = a.idtypeacte
WHERE a.etat = 11
GROUP BY a.idcommune, c.nom, a.idtypeacte, t.nom, TRUNC(a.dateacte);

CREATE OR REPLACE VIEW DASHBOARD_LIB AS
SELECT a.idcommune || ':' || a.idtypeacte || ':' || TO_CHAR(TRUNC(a.dateacte), 'YYYYMMDD') AS id,
       a.idcommune AS idcommune, c.nom AS communelib,
       a.idtypeacte AS idtypeacte, t.nom AS typelib,
       TRUNC(a.dateacte) AS jour,
       COUNT(*) AS nb,
       SUM(a.montant) AS montant
FROM ACTE a
JOIN COMMUNE c ON c.id = a.idcommune
JOIN TYPE_ACTE t ON t.id = a.idtypeacte
WHERE a.etat = 11
GROUP BY a.idcommune, c.nom, a.idtypeacte, t.nom, TRUNC(a.dateacte);

CREATE OR REPLACE VIEW ACTE_STATUT AS
SELECT a.idactecible || ':' || a.idtypeacte AS id,
       a.idactecible AS idacte, a.idtypeacte, t.nom AS typelib, COUNT(*) AS nb
FROM acte a JOIN type_acte t ON t.id = a.idtypeacte
WHERE a.idactecible IS NOT NULL AND a.etat = 11
GROUP BY a.idactecible, a.idtypeacte, t.nom;

-- ============================================================================
-- 8. SÉQUENCES + FONCTIONS
-- ============================================================================

-- COMMUNE
CREATE SEQUENCE SEQ_COMMUNE START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE OR REPLACE FUNCTION getseq_commune RETURN NUMBER IS
  v_seq NUMBER;
BEGIN
  SELECT SEQ_COMMUNE.NEXTVAL INTO v_seq FROM DUAL;
  RETURN v_seq;
END;
/

-- FOKONTANY
CREATE SEQUENCE SEQ_FOKONTANY START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE OR REPLACE FUNCTION getseq_fokontany RETURN NUMBER IS
  v_seq NUMBER;
BEGIN
  SELECT SEQ_FOKONTANY.NEXTVAL INTO v_seq FROM DUAL;
  RETURN v_seq;
END;
/

-- LOGEMENT
CREATE SEQUENCE SEQ_LOGEMENT START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE OR REPLACE FUNCTION getseq_logement RETURN NUMBER IS
  v_seq NUMBER;
BEGIN
  SELECT SEQ_LOGEMENT.NEXTVAL INTO v_seq FROM DUAL;
  RETURN v_seq;
END;
/

-- SEXE
CREATE SEQUENCE SEQ_SEXE START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE OR REPLACE FUNCTION getseq_sexe RETURN NUMBER IS
  v_seq NUMBER;
BEGIN
  SELECT SEQ_SEXE.NEXTVAL INTO v_seq FROM DUAL;
  RETURN v_seq;
END;
/

-- TYPE_ACTE
CREATE SEQUENCE SEQ_TYPE_ACTE START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE OR REPLACE FUNCTION getseq_type_acte RETURN NUMBER IS
  v_seq NUMBER;
BEGIN
  SELECT SEQ_TYPE_ACTE.NEXTVAL INTO v_seq FROM DUAL;
  RETURN v_seq;
END;
/

-- TYPE_ACTE_CHAMP
CREATE SEQUENCE SEQ_TYPE_ACTE_CHAMP START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE OR REPLACE FUNCTION getseq_type_acte_champ RETURN NUMBER IS
  v_seq NUMBER;
BEGIN
  SELECT SEQ_TYPE_ACTE_CHAMP.NEXTVAL INTO v_seq FROM DUAL;
  RETURN v_seq;
END;
/

-- TYPE_ACTE_NECESSAIRE
CREATE SEQUENCE SEQ_TYPE_ACTE_NECESSAIRE START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE OR REPLACE FUNCTION getseq_type_acte_necessaire RETURN NUMBER IS
  v_seq NUMBER;
BEGIN
  SELECT SEQ_TYPE_ACTE_NECESSAIRE.NEXTVAL INTO v_seq FROM DUAL;
  RETURN v_seq;
END;
/

-- ACTE
CREATE SEQUENCE SEQ_ACTE START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE OR REPLACE FUNCTION getseq_acte RETURN NUMBER IS
  v_seq NUMBER;
BEGIN
  SELECT SEQ_ACTE.NEXTVAL INTO v_seq FROM DUAL;
  RETURN v_seq;
END;
/

-- ACTE_PERSONNE
CREATE SEQUENCE SEQ_ACTE_PERSONNE START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE OR REPLACE FUNCTION getseq_acte_personne RETURN NUMBER IS
  v_seq NUMBER;
BEGIN
  SELECT SEQ_ACTE_PERSONNE.NEXTVAL INTO v_seq FROM DUAL;
  RETURN v_seq;
END;
/

-- RESIDENCE
CREATE SEQUENCE SEQ_RESIDENCE START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE OR REPLACE FUNCTION getseq_residence RETURN NUMBER IS
  v_seq NUMBER;
BEGIN
  SELECT SEQ_RESIDENCE.NEXTVAL INTO v_seq FROM DUAL;
  RETURN v_seq;
END;
/

-- PERSONNE
CREATE SEQUENCE SEQ_PERSONNE START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE OR REPLACE FUNCTION getseq_personne RETURN NUMBER IS
  v_seq NUMBER;
BEGIN
  SELECT SEQ_PERSONNE.NEXTVAL INTO v_seq FROM DUAL;
  RETURN v_seq;
END;
/

-- MARIAGE
CREATE SEQUENCE SEQ_MARIAGE START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE OR REPLACE FUNCTION getseq_mariage RETURN NUMBER IS
  v_seq NUMBER;
BEGIN
  SELECT SEQ_MARIAGE.NEXTVAL INTO v_seq FROM DUAL;
  RETURN v_seq;
END;
/

COMMIT;