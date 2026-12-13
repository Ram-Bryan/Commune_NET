-- Migration des colonnes TYPE_ACTE / ACTE ajoutées pour les opérations configurables.
-- À exécuter après 4-schema.sql sur une base existante.

ALTER TABLE TYPE_ACTE ADD (operation VARCHAR2(30));
ALTER TABLE TYPE_ACTE ADD (personnesmin NUMBER(2) DEFAULT 1 NOT NULL);
ALTER TABLE TYPE_ACTE ADD (personnesmax NUMBER(2));
ALTER TABLE TYPE_ACTE ADD (lignesinitiales NUMBER(2) DEFAULT 1 NOT NULL);
ALTER TABLE TYPE_ACTE ADD (ageminimum NUMBER(3));
ALTER TABLE TYPE_ACTE ADD (dateevenementobligatoire NUMBER(1) DEFAULT 0 NOT NULL);
ALTER TABLE TYPE_ACTE ADD (logementobligatoire NUMBER(1) DEFAULT 0 NOT NULL);
ALTER TABLE TYPE_ACTE ADD (ciblepossible NUMBER(1) DEFAULT 0 NOT NULL);
ALTER TABLE TYPE_ACTE ADD (attestationobligatoire NUMBER(1) DEFAULT 0 NOT NULL);

UPDATE TYPE_ACTE SET operation = ID WHERE operation IS NULL;

ALTER TABLE TYPE_ACTE MODIFY (operation VARCHAR2(30) NOT NULL);

ALTER TABLE TYPE_ACTE ADD CONSTRAINT typeacte_operation_ck CHECK (operation IN
  ('NAISSANCE','DECES','MARIAGE','DIVORCE','RESIDENCE','CERTIFICATION','LEGALISATION','DEMENAGEMENT','CIN'));
ALTER TABLE TYPE_ACTE ADD CONSTRAINT typeacte_pers_ck CHECK
  (personnesmin >= 1 AND (personnesmax IS NULL OR personnesmax >= personnesmin) AND lignesinitiales >= 1);
ALTER TABLE TYPE_ACTE ADD CONSTRAINT typeacte_age_ck CHECK (ageminimum IS NULL OR ageminimum > 0);
ALTER TABLE TYPE_ACTE ADD CONSTRAINT typeacte_flags_ck CHECK
  (dateevenementobligatoire IN (0,1) AND logementobligatoire IN (0,1)
   AND ciblepossible IN (0,1) AND attestationobligatoire IN (0,1));

ALTER TABLE ACTE ADD idactecible VARCHAR2(50);
ALTER TABLE ACTE ADD CONSTRAINT acte_cible_fk FOREIGN KEY (idactecible) REFERENCES ACTE(id);
ALTER TABLE ACTE ADD CONSTRAINT acte_cible_ck CHECK (idactecible IS NULL OR idactecible <> id);
CREATE INDEX acte_cible_idx ON ACTE (idactecible);

CREATE OR REPLACE VIEW ACTE_STATUT AS
SELECT a.idactecible || ':' || a.idtypeacte AS id,
       a.idactecible AS idacte, a.idtypeacte, t.nom AS typelib, COUNT(*) AS nb
FROM acte a JOIN type_acte t ON t.id = a.idtypeacte
WHERE a.idactecible IS NOT NULL AND a.etat = 11
GROUP BY a.idactecible, a.idtypeacte, t.nom;

COMMIT;
