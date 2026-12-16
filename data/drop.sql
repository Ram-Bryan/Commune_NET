-- ============================================================================
-- PROJET COMMUNE — Suppression totale (wipe)
-- Ordre : vues → index → tables (enfants d'abord, parents après) → séquences → fonctions
-- ============================================================================

-- ============================================================================
-- 1. VUES
-- ============================================================================
DROP VIEW RESIDENCE_ACTUELLE;
DROP VIEW PERSONNE_LIB;
DROP VIEW ACTE_LIB;
DROP VIEW LOGEMENT_LIB;
DROP VIEW FOKONTANY_LIB;
DROP VIEW COMMUNE_LIB;
DROP VIEW RECETTE_ACTE;
DROP VIEW DASHBOARD_LIB;
DROP VIEW ACTE_STATUT;
DROP VIEW ACTE_PERSONNE_LIB;
DROP VIEW FAMILLE_LIB;
DROP VIEW RESIDENCE_LIB;

-- ============================================================================
-- 2. INDEX CUSTOM (les index PK sont supprimés avec les tables)
-- ============================================================================
DROP INDEX MARIAGE_OUVERT1_UK;
DROP INDEX MARIAGE_OUVERT2_UK;
DROP INDEX FOKONTANY_COM_IDX;
DROP INDEX LOGEMENT_FOK_IDX;
DROP INDEX PERSONNE_PERE_IDX;
DROP INDEX PERSONNE_MERE_IDX;
DROP INDEX ACTE_DEMANDEUR_IDX;
DROP INDEX ACTE_TYPE_IDX;
DROP INDEX ACTE_COMMUNE_DT_IDX;
DROP INDEX ACTEPERS_PERS_IDX;
DROP INDEX RESID_LOG_IDX;
DROP INDEX MARIAGE_C1_IDX;
DROP INDEX MARIAGE_C2_IDX;

-- ============================================================================
-- 3. TABLES (dans l'ordre inverse des dépendances FK)
-- ============================================================================

-- Feuilles / enfants
DROP TABLE ACTE_PERSONNE;
DROP TABLE RESIDENCE;
DROP TABLE MARIAGE;

-- ACTE dépend de TYPE_ACTE, COMMUNE, PERSONNE, LOGEMENT, ACTE (self)
DROP TABLE ACTE;

-- PERSONNE dépend de SEXE, PERSONNE (self)
DROP TABLE PERSONNE;

-- Tables de référence
DROP TABLE TYPE_ACTE_CHAMP;
DROP TABLE TYPE_ACTE_NECESSAIRE;
DROP TABLE TYPE_ACTE;
DROP TABLE SEXE;

-- Géographie
DROP TABLE LOGEMENT;
DROP TABLE FOKONTANY;
DROP TABLE COMMUNE;

-- ============================================================================
-- 4. SÉQUENCES
-- ============================================================================
DROP SEQUENCE SEQ_COMMUNE;
DROP SEQUENCE SEQ_FOKONTANY;
DROP SEQUENCE SEQ_LOGEMENT;
DROP SEQUENCE SEQ_SEXE;
DROP SEQUENCE SEQ_TYPE_ACTE;
DROP SEQUENCE SEQ_TYPE_ACTE_CHAMP;
DROP SEQUENCE SEQ_TYPE_ACTE_NECESSAIRE;
DROP SEQUENCE SEQ_ACTE;
DROP SEQUENCE SEQ_ACTE_PERSONNE;
DROP SEQUENCE SEQ_RESIDENCE;
DROP SEQUENCE SEQ_PERSONNE;
DROP SEQUENCE SEQ_MARIAGE;

-- ============================================================================
-- 5. FONCTIONS PL/SQL
-- ============================================================================
DROP FUNCTION getseq_commune;
DROP FUNCTION getseq_fokontany;
DROP FUNCTION getseq_logement;
DROP FUNCTION getseq_sexe;
DROP FUNCTION getseq_type_acte;
DROP FUNCTION getseq_type_acte_champ;
DROP FUNCTION getseq_type_acte_necessaire;
DROP FUNCTION getseq_acte;
DROP FUNCTION getseq_acte_personne;
DROP FUNCTION getseq_residence;
DROP FUNCTION getseq_personne;
DROP FUNCTION getseq_mariage;