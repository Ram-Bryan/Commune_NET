-- ============================================================================
-- JEU DE DONNÉES DE DÉMONSTRATION — PROJET COMMUNE
-- 5 communes, 10 fokontany, 15 logements, 12 personnes, résidences, mariage
-- ============================================================================

-- ----------------------------------------------------------------------------
-- 1. SEXE (2)
-- ----------------------------------------------------------------------------
INSERT INTO SEXE (id, libelle) VALUES ('SEX_M', 'Masculin');
INSERT INTO SEXE (id, libelle) VALUES ('SEX_F', 'Feminin');

-- ----------------------------------------------------------------------------
-- 2. TYPE_ACTE (10 codes stables)
-- ----------------------------------------------------------------------------
INSERT INTO TYPE_ACTE (id, nom, prix, dureevaliditemois, operation, personnesmin, personnesmax, ageminimum, ciblepossible) VALUES ('NAISSANCE',     'Acte de naissance',           5000, NULL, 'NAISSANCE',     1, 1,    NULL, 0);
INSERT INTO TYPE_ACTE (id, nom, prix, dureevaliditemois, operation, personnesmin, personnesmax, ageminimum, ciblepossible) VALUES ('DECES',         'Acte de deces',               5000, NULL, 'DECES',         1, 1,    NULL, 0);
INSERT INTO TYPE_ACTE (id, nom, prix, dureevaliditemois, operation, personnesmin, personnesmax, ageminimum, ciblepossible) VALUES ('MARIAGE',       'Acte de mariage',            10000, NULL, 'MARIAGE',       2, 2,    18,   0);
INSERT INTO TYPE_ACTE (id, nom, prix, dureevaliditemois, operation, personnesmin, personnesmax, ageminimum, ciblepossible) VALUES ('DIVORCE',       'Acte de divorce',            10000, NULL, 'DIVORCE',       2, 2,    NULL, 0);
INSERT INTO TYPE_ACTE (id, nom, prix, dureevaliditemois, operation, personnesmin, personnesmax, ageminimum, ciblepossible) VALUES ('RESIDENCE',     'Certificat de residence',     2000, NULL, 'RESIDENCE',     1, 1,    NULL, 0);
INSERT INTO TYPE_ACTE (id, nom, prix, dureevaliditemois, operation, personnesmin, personnesmax, ageminimum, ciblepossible) VALUES ('CERTIFICATION', 'Certification',               3000, NULL, 'CERTIFICATION', 1, NULL, NULL, 1);
INSERT INTO TYPE_ACTE (id, nom, prix, dureevaliditemois, operation, personnesmin, personnesmax, ageminimum, ciblepossible) VALUES ('LEGALISATION',  'Legalisation',                3000, NULL, 'LEGALISATION',  1, NULL, NULL, 1);
INSERT INTO TYPE_ACTE (id, nom, prix, dureevaliditemois, operation, personnesmin, personnesmax, ageminimum, ciblepossible) VALUES ('DEMENAGEMENT',  'Acte de demenagement',        5000, NULL, 'DEMENAGEMENT',  1, NULL, NULL, 0);
INSERT INTO TYPE_ACTE (id, nom, prix, dureevaliditemois, operation, personnesmin, personnesmax, ageminimum, ciblepossible) VALUES ('CIN',           'Carte d''identite nationale', 10000, 120, 'CIN',            1, 1,    18,   0);
INSERT INTO TYPE_ACTE (id, nom, prix, dureevaliditemois, operation, personnesmin, personnesmax, ageminimum, ciblepossible) VALUES ('AUTRE',         'Autre acte',                   0, NULL, 'AUTRE',          1, NULL, NULL, 0);

-- ----------------------------------------------------------------------------
-- 2 bis. TYPE_ACTE_CHAMP (11 champs spécifiques)
-- ----------------------------------------------------------------------------
INSERT INTO TYPE_ACTE_CHAMP (id, idtypeacte, nomchamp, obligatoire) VALUES ('TAC001', 'NAISSANCE',     'idlogement',      0);
INSERT INTO TYPE_ACTE_CHAMP (id, idtypeacte, nomchamp, obligatoire) VALUES ('TAC002', 'DECES',         'dateevenement',   1);
INSERT INTO TYPE_ACTE_CHAMP (id, idtypeacte, nomchamp, obligatoire) VALUES ('TAC003', 'MARIAGE',       'dateevenement',   0);
INSERT INTO TYPE_ACTE_CHAMP (id, idtypeacte, nomchamp, obligatoire) VALUES ('TAC004', 'DIVORCE',       'dateevenement',   0);
INSERT INTO TYPE_ACTE_CHAMP (id, idtypeacte, nomchamp, obligatoire) VALUES ('TAC005', 'DEMENAGEMENT',  'idlogement',      1);
INSERT INTO TYPE_ACTE_CHAMP (id, idtypeacte, nomchamp, obligatoire) VALUES ('TAC006', 'DEMENAGEMENT',  'dateevenement',   0);
INSERT INTO TYPE_ACTE_CHAMP (id, idtypeacte, nomchamp, obligatoire) VALUES ('TAC007', 'CERTIFICATION', 'idactecible',     0);
INSERT INTO TYPE_ACTE_CHAMP (id, idtypeacte, nomchamp, obligatoire) VALUES ('TAC008', 'CERTIFICATION', 'designation',     0);
INSERT INTO TYPE_ACTE_CHAMP (id, idtypeacte, nomchamp, obligatoire) VALUES ('TAC009', 'LEGALISATION',  'idactecible',     0);
INSERT INTO TYPE_ACTE_CHAMP (id, idtypeacte, nomchamp, obligatoire) VALUES ('TAC010', 'LEGALISATION',  'designation',     0);
INSERT INTO TYPE_ACTE_CHAMP (id, idtypeacte, nomchamp, obligatoire) VALUES ('TAC011', 'CIN',           'idacteprecedent', 0);

-- ----------------------------------------------------------------------------
-- 3. COMMUNE (5) — polygones rectangulaires simples, coordonnées [lon, lat]
--    Toutes autour d'Antananarivo, WGS84
-- ----------------------------------------------------------------------------
INSERT INTO COMMUNE (id, nom, geojson) VALUES (
  'COM001', 'Commune d''Analamahitsy',
  '{"type":"Polygon","coordinates":[[[47.50,-18.95],[47.55,-18.95],[47.55,-18.90],[47.50,-18.90],[47.50,-18.95]]]}'
);
INSERT INTO COMMUNE (id, nom, geojson) VALUES (
  'COM002', 'Commune d''Ivandry',
  '{"type":"Polygon","coordinates":[[[47.55,-18.95],[47.60,-18.95],[47.60,-18.90],[47.55,-18.90],[47.55,-18.95]]]}'
);
INSERT INTO COMMUNE (id, nom, geojson) VALUES (
  'COM003', 'Commune d''Ambatobe',
  '{"type":"Polygon","coordinates":[[[47.60,-18.95],[47.65,-18.95],[47.65,-18.90],[47.60,-18.90],[47.60,-18.95]]]}'
);
INSERT INTO COMMUNE (id, nom, geojson) VALUES (
  'COM004', 'Commune d''Ankadikely',
  '{"type":"Polygon","coordinates":[[[47.50,-19.00],[47.55,-19.00],[47.55,-18.95],[47.50,-18.95],[47.50,-19.00]]]}'
);
INSERT INTO COMMUNE (id, nom, geojson) VALUES (
  'COM005', 'Commune de Talatamaty',
  '{"type":"Polygon","coordinates":[[[47.55,-19.00],[47.60,-19.00],[47.60,-18.95],[47.55,-18.95],[47.55,-19.00]]]}'
);

-- ----------------------------------------------------------------------------
-- 4. FOKONTANY (10) — 2 par commune
-- ----------------------------------------------------------------------------
-- COM001
INSERT INTO FOKONTANY (id, idcommune, nom, geojson) VALUES (
  'FOK001', 'COM001', 'Fokontany Ambohipo',
  '{"type":"Polygon","coordinates":[[[47.50,-18.95],[47.525,-18.95],[47.525,-18.90],[47.50,-18.90],[47.50,-18.95]]]}'
);
INSERT INTO FOKONTANY (id, idcommune, nom, geojson) VALUES (
  'FOK002', 'COM001', 'Fokontany Ankadifotsy',
  '{"type":"Polygon","coordinates":[[[47.525,-18.95],[47.55,-18.95],[47.55,-18.90],[47.525,-18.90],[47.525,-18.95]]]}'
);
-- COM002
INSERT INTO FOKONTANY (id, idcommune, nom, geojson) VALUES (
  'FOK003', 'COM002', 'Fokontany Ivandry Centre',
  '{"type":"Polygon","coordinates":[[[47.55,-18.95],[47.575,-18.95],[47.575,-18.90],[47.55,-18.90],[47.55,-18.95]]]}'
);
INSERT INTO FOKONTANY (id, idcommune, nom, geojson) VALUES (
  'FOK004', 'COM002', 'Fokontany Ambatobe',
  '{"type":"Polygon","coordinates":[[[47.575,-18.95],[47.60,-18.95],[47.60,-18.90],[47.575,-18.90],[47.575,-18.95]]]}'
);
-- COM003
INSERT INTO FOKONTANY (id, idcommune, nom, geojson) VALUES (
  'FOK005', 'COM003', 'Fokontany Ambatobe Nord',
  '{"type":"Polygon","coordinates":[[[47.60,-18.95],[47.625,-18.95],[47.625,-18.90],[47.60,-18.90],[47.60,-18.95]]]}'
);
INSERT INTO FOKONTANY (id, idcommune, nom, geojson) VALUES (
  'FOK006', 'COM003', 'Fokontany Ambatobe Sud',
  '{"type":"Polygon","coordinates":[[[47.625,-18.95],[47.65,-18.95],[47.65,-18.90],[47.625,-18.90],[47.625,-18.95]]]}'
);
-- COM004
INSERT INTO FOKONTANY (id, idcommune, nom, geojson) VALUES (
  'FOK007', 'COM004', 'Fokontany Ankadikely Est',
  '{"type":"Polygon","coordinates":[[[47.50,-19.00],[47.525,-19.00],[47.525,-18.95],[47.50,-18.95],[47.50,-19.00]]]}'
);
INSERT INTO FOKONTANY (id, idcommune, nom, geojson) VALUES (
  'FOK008', 'COM004', 'Fokontany Ankadikely Ouest',
  '{"type":"Polygon","coordinates":[[[47.525,-19.00],[47.55,-19.00],[47.55,-18.95],[47.525,-18.95],[47.525,-19.00]]]}'
);
-- COM005
INSERT INTO FOKONTANY (id, idcommune, nom, geojson) VALUES (
  'FOK009', 'COM005', 'Fokontany Talatamaty Centre',
  '{"type":"Polygon","coordinates":[[[47.55,-19.00],[47.575,-19.00],[47.575,-18.95],[47.55,-18.95],[47.55,-19.00]]]}'
);
INSERT INTO FOKONTANY (id, idcommune, nom, geojson) VALUES (
  'FOK010', 'COM005', 'Fokontany Talatamaty Nord',
  '{"type":"Polygon","coordinates":[[[47.575,-19.00],[47.60,-19.00],[47.60,-18.95],[47.575,-18.95],[47.575,-19.00]]]}'
);

-- ----------------------------------------------------------------------------
-- 5. LOGEMENT (15) — coordonnées tombant dans les polygones de leur fokontany
-- ----------------------------------------------------------------------------
INSERT INTO LOGEMENT (id, idfokontany, nom, longitude, latitude) VALUES ('LOG001', 'FOK001', 'Lot 12 Ambohipo',        47.510, -18.930);
INSERT INTO LOGEMENT (id, idfokontany, nom, longitude, latitude) VALUES ('LOG002', 'FOK001', 'Lot 45 Ambohipo',        47.515, -18.925);
INSERT INTO LOGEMENT (id, idfokontany, nom, longitude, latitude) VALUES ('LOG003', 'FOK002', 'Lot 7 Ankadifotsy',      47.535, -18.940);
INSERT INTO LOGEMENT (id, idfokontany, nom, longitude, latitude) VALUES ('LOG004', 'FOK002', 'Lot 9 Ankadifotsy',      47.540, -18.935);
INSERT INTO LOGEMENT (id, idfokontany, nom, longitude, latitude) VALUES ('LOG005', 'FOK003', 'Lot 3 Ivandry',          47.560, -18.930);
INSERT INTO LOGEMENT (id, idfokontany, nom, longitude, latitude) VALUES ('LOG006', 'FOK003', 'Lot 15 Ivandry',         47.565, -18.925);
INSERT INTO LOGEMENT (id, idfokontany, nom, longitude, latitude) VALUES ('LOG007', 'FOK004', 'Lot 21 Ambatobe',        47.585, -18.925);
INSERT INTO LOGEMENT (id, idfokontany, nom, longitude, latitude) VALUES ('LOG008', 'FOK004', 'Lot 33 Ambatobe',        47.590, -18.920);
INSERT INTO LOGEMENT (id, idfokontany, nom, longitude, latitude) VALUES ('LOG009', 'FOK005', 'Lot 5 Ambatobe Nord',    47.610, -18.930);
INSERT INTO LOGEMENT (id, idfokontany, nom, longitude, latitude) VALUES ('LOG010', 'FOK005', 'Lot 8 Ambatobe Nord',    47.615, -18.925);
INSERT INTO LOGEMENT (id, idfokontany, nom, longitude, latitude) VALUES ('LOG011', 'FOK006', 'Lot 11 Ambatobe Sud',    47.630, -18.930);
INSERT INTO LOGEMENT (id, idfokontany, nom, longitude, latitude) VALUES ('LOG012', 'FOK007', 'Lot 2 Ankadikely Est',   47.510, -18.970);
INSERT INTO LOGEMENT (id, idfokontany, nom, longitude, latitude) VALUES ('LOG013', 'FOK007', 'Lot 4 Ankadikely Est',   47.515, -18.975);
INSERT INTO LOGEMENT (id, idfokontany, nom, longitude, latitude) VALUES ('LOG014', 'FOK008', 'Lot 6 Ankadikely Ouest', 47.535, -18.970);
INSERT INTO LOGEMENT (id, idfokontany, nom, longitude, latitude) VALUES ('LOG015', 'FOK009', 'Lot 1 Talatamaty',       47.560, -18.970);

-- ----------------------------------------------------------------------------
-- 6. PERSONNE (12)
--    Les parents sont insérés avant les enfants (FK PERSONNE auto-référente),
--    l'enfant d'Andry après son père.
-- ----------------------------------------------------------------------------
-- PER007 père de Rakoto (M)
INSERT INTO PERSONNE (id, nom, prenom, idsexe, datenaissance, lieunaissance, idpere, idmere, datedeces)
VALUES ('PER007', 'Rakoto', 'Ancien', 'SEX_M', DATE '1950-01-01', 'Antananarivo', NULL, NULL, NULL);

-- PER008 mère de Rasoa (F)
INSERT INTO PERSONNE (id, nom, prenom, idsexe, datenaissance, lieunaissance, idpere, idmere, datedeces)
VALUES ('PER008', 'Soa', 'Helene', 'SEX_F', DATE '1955-06-20', 'Antananarivo', NULL, NULL, NULL);

-- PER001 Rakoto Jean (M) — conjoint principal, résident LOG001
INSERT INTO PERSONNE (id, nom, prenom, idsexe, datenaissance, lieunaissance, idpere, idmere, datedeces)
VALUES ('PER001', 'Rakoto', 'Jean', 'SEX_M', DATE '1980-03-15', 'Antananarivo', 'PER007', NULL, NULL);

-- PER002 Rasoa Marie (F) — conjointe principale, résidente LOG001
INSERT INTO PERSONNE (id, nom, prenom, idsexe, datenaissance, lieunaissance, idpere, idmere, datedeces)
VALUES ('PER002', 'Rasoa', 'Marie', 'SEX_F', DATE '1985-07-22', 'Antananarivo', NULL, 'PER008', NULL);

-- PER003 enfant (M) — résident LOG001
INSERT INTO PERSONNE (id, nom, prenom, idsexe, datenaissance, lieunaissance, idpere, idmere, datedeces)
VALUES ('PER003', 'Rakoto', 'Paul', 'SEX_M', DATE '2010-01-10', 'Antananarivo', 'PER001', 'PER002', NULL);

-- PER004 enfant (F) — résidente LOG001
INSERT INTO PERSONNE (id, nom, prenom, idsexe, datenaissance, lieunaissance, idpere, idmere, datedeces)
VALUES ('PER004', 'Rakoto', 'Sophie', 'SEX_F', DATE '2012-05-30', 'Antananarivo', 'PER001', 'PER002', NULL);

-- PER005 personne seule (M) — résident LOG003
INSERT INTO PERSONNE (id, nom, prenom, idsexe, datenaissance, lieunaissance, idpere, idmere, datedeces)
VALUES ('PER005', 'Randria', 'Michel', 'SEX_M', DATE '1990-11-05', 'Toamasina', NULL, NULL, NULL);

-- PER006 personne extérieure (M) — futur époux, sans résidence initiale
INSERT INTO PERSONNE (id, nom, prenom, idsexe, datenaissance, lieunaissance, idpere, idmere, datedeces)
VALUES ('PER006', 'Andry', 'Nicolas', 'SEX_M', DATE '1988-02-14', 'Fianarantsoa', NULL, NULL, NULL);

-- PER009 enfant d'Andry (M) — sans résidence initiale (extérieur)
INSERT INTO PERSONNE (id, nom, prenom, idsexe, datenaissance, lieunaissance, idpere, idmere, datedeces)
VALUES ('PER009', 'Andry', 'Kevin', 'SEX_M', DATE '2015-09-12', 'Fianarantsoa', 'PER006', NULL, NULL);

-- PER010 personne pour scénario décès (F) — résidente LOG005
INSERT INTO PERSONNE (id, nom, prenom, idsexe, datenaissance, lieunaissance, idpere, idmere, datedeces)
VALUES ('PER010', 'Rabe', 'Odette', 'SEX_F', DATE '1945-04-04', 'Antananarivo', NULL, NULL, NULL);

-- PER011 personne seule (F) — résidente LOG009 (COM003)
INSERT INTO PERSONNE (id, nom, prenom, idsexe, datenaissance, lieunaissance, idpere, idmere, datedeces)
VALUES ('PER011', 'Ravelo', 'Clarisse', 'SEX_F', DATE '1992-08-18', 'Antsirabe', NULL, NULL, NULL);

-- PER012 personne seule (M) — résident LOG012 (COM004)
INSERT INTO PERSONNE (id, nom, prenom, idsexe, datenaissance, lieunaissance, idpere, idmere, datedeces)
VALUES ('PER012', 'Razafy', 'Patrick', 'SEX_M', DATE '1978-12-01', 'Antananarivo', NULL, NULL, NULL);

-- ----------------------------------------------------------------------------
-- 7. RESIDENCE initiales (« reprise de données », idactedebut NULL)
-- ----------------------------------------------------------------------------
-- Couple + enfants au LOG001 (FOK001, COM001)
INSERT INTO RESIDENCE (id, idpersonne, idlogement, datedebut, idactedebut) VALUES ('RES001', 'PER001', 'LOG001', DATE '2010-01-01', NULL);
INSERT INTO RESIDENCE (id, idpersonne, idlogement, datedebut, idactedebut) VALUES ('RES002', 'PER002', 'LOG001', DATE '2010-01-01', NULL);
INSERT INTO RESIDENCE (id, idpersonne, idlogement, datedebut, idactedebut) VALUES ('RES003', 'PER003', 'LOG001', DATE '2010-01-10', NULL);
INSERT INTO RESIDENCE (id, idpersonne, idlogement, datedebut, idactedebut) VALUES ('RES004', 'PER004', 'LOG001', DATE '2012-05-30', NULL);

-- Personne seule au LOG003 (FOK002, COM001)
INSERT INTO RESIDENCE (id, idpersonne, idlogement, datedebut, idactedebut) VALUES ('RES005', 'PER005', 'LOG003', DATE '2015-01-01', NULL);

-- PER006 et PER009 (extérieurs) : aucune résidence initiale (arrivée à créer par acte DEMENAGEMENT)

-- PER010 au LOG005 (FOK003, COM002)
INSERT INTO RESIDENCE (id, idpersonne, idlogement, datedebut, idactedebut) VALUES ('RES006', 'PER010', 'LOG005', DATE '2018-01-01', NULL);

-- PER011 au LOG009 (FOK005, COM003)
INSERT INTO RESIDENCE (id, idpersonne, idlogement, datedebut, idactedebut) VALUES ('RES007', 'PER011', 'LOG009', DATE '2019-05-01', NULL);

-- PER012 au LOG012 (FOK007, COM004)
INSERT INTO RESIDENCE (id, idpersonne, idlogement, datedebut, idactedebut) VALUES ('RES008', 'PER012', 'LOG012', DATE '2017-03-01', NULL);

-- Parents : reprise de données aussi (facultatif, pour cohérence des fiches)
INSERT INTO RESIDENCE (id, idpersonne, idlogement, datedebut, idactedebut) VALUES ('RES009', 'PER007', 'LOG002', DATE '2000-01-01', NULL);
INSERT INTO RESIDENCE (id, idpersonne, idlogement, datedebut, idactedebut) VALUES ('RES010', 'PER008', 'LOG004', DATE '2000-01-01', NULL);

-- ----------------------------------------------------------------------------
-- 8. MARIAGE ouvert du couple principal (reprise de données)
--    idactedebut NULL = reprise ; le schéma l'autorise.
--    Alternative : passer par un acte MARIAGE visé pour respecter le flux.
-- ----------------------------------------------------------------------------
INSERT INTO MARIAGE (id, idconjoint1, idconjoint2, datedebut, idactedebut, idactefin)
VALUES ('MAR001', 'PER001', 'PER002', DATE '2008-06-15', NULL, NULL);

-- ----------------------------------------------------------------------------
-- 9. ACTES de démonstration visés (etat = 11) pour le tableau de bord
--    et pour tester les écrans « fiche d'acte » / « fiche personne »
-- ----------------------------------------------------------------------------
-- ACT001 : acte de naissance visé pour PER003 (demandeur PER001)
INSERT INTO ACTE (id, idtypeacte, idcommune, iddemandeur, dateacte, dateevenement, idlogement, montant, etat, iduser, dateexpiration, idacteprecedent, idactecible, designation)
VALUES ('ACT001', 'NAISSANCE', 'COM001', 'PER001', DATE '2010-01-20', DATE '2010-01-10', 'LOG001', 5000, 11, '0', NULL, NULL, NULL, NULL);
INSERT INTO ACTE_PERSONNE (id, idacte, idpersonne, etat, iduser) VALUES ('APE001', 'ACT001', 'PER003', 11, '0');

-- ACT002 : certificat de résidence visé pour PER001
INSERT INTO ACTE (id, idtypeacte, idcommune, iddemandeur, dateacte, dateevenement, idlogement, montant, etat, iduser, dateexpiration, idacteprecedent, idactecible, designation)
VALUES ('ACT002', 'RESIDENCE', 'COM001', 'PER001', DATE '2024-01-15', NULL, NULL, 2000, 11, '0', NULL, NULL, NULL, NULL);
INSERT INTO ACTE_PERSONNE (id, idacte, idpersonne, etat, iduser) VALUES ('APE002', 'ACT002', 'PER001', 11, '0');

-- ACT003 : CIN visée pour PER005 (renouvelable — dateexpiration calculée)
INSERT INTO ACTE (id, idtypeacte, idcommune, iddemandeur, dateacte, dateevenement, idlogement, montant, etat, iduser, dateexpiration, idacteprecedent, idactecible, designation)
VALUES ('ACT003', 'CIN', 'COM001', 'PER005', DATE '2023-03-01', NULL, NULL, 10000, 11, '0', DATE '2033-03-01', NULL, NULL, NULL);
INSERT INTO ACTE_PERSONNE (id, idacte, idpersonne, etat, iduser) VALUES ('APE003', 'ACT003', 'PER005', 11, '0');

-- ACT004 : acte de naissance visé pour PER004 (demandeur PER002) — COM001
INSERT INTO ACTE (id, idtypeacte, idcommune, iddemandeur, dateacte, dateevenement, idlogement, montant, etat, iduser, dateexpiration, idacteprecedent, idactecible, designation)
VALUES ('ACT004', 'NAISSANCE', 'COM001', 'PER002', DATE '2012-06-05', DATE '2012-05-30', 'LOG001', 5000, 11, '0', NULL, NULL, NULL, NULL);
INSERT INTO ACTE_PERSONNE (id, idacte, idpersonne, etat, iduser) VALUES ('APE004', 'ACT004', 'PER004', 11, '0');

-- ACT005 : certification visée (demandeur PER005, personne PER005)
INSERT INTO ACTE (id, idtypeacte, idcommune, iddemandeur, dateacte, dateevenement, idlogement, montant, etat, iduser, dateexpiration, idacteprecedent, idactecible, designation)
VALUES ('ACT005', 'CERTIFICATION', 'COM001', 'PER005', DATE '2024-02-10', NULL, NULL, 3000, 11, '0', NULL, NULL, 'ACT003', 'Copie conforme du diplome CEPE');
INSERT INTO ACTE_PERSONNE (id, idacte, idpersonne, etat, iduser) VALUES ('APE005', 'ACT005', 'PER005', 11, '0');

-- ACT006 : acte de mariage visé à COM003 (PER010 x PER011, mariage ouvert MAR002)
INSERT INTO ACTE (id, idtypeacte, idcommune, iddemandeur, dateacte, dateevenement, idlogement, montant, etat, iduser, dateexpiration, idacteprecedent, idactecible, designation)
VALUES ('ACT006', 'MARIAGE', 'COM003', 'PER010', DATE '2020-09-12', DATE '2020-09-12', NULL, 10000, 11, '0', NULL, NULL, NULL, NULL);
INSERT INTO ACTE_PERSONNE (id, idacte, idpersonne, etat, iduser) VALUES ('APE006', 'ACT006', 'PER010', 11, '0');
INSERT INTO ACTE_PERSONNE (id, idacte, idpersonne, etat, iduser) VALUES ('APE007', 'ACT006', 'PER011', 11, '0');
INSERT INTO MARIAGE (id, idconjoint1, idconjoint2, datedebut, idactedebut, idactefin)
VALUES ('MAR002', 'PER010', 'PER011', DATE '2020-09-12', 'ACT006', NULL);

-- ACT007 : certificat de résidence visé à COM004 (demandeur PER012)
INSERT INTO ACTE (id, idtypeacte, idcommune, iddemandeur, dateacte, dateevenement, idlogement, montant, etat, iduser, dateexpiration, idacteprecedent, idactecible, designation)
VALUES ('ACT007', 'RESIDENCE', 'COM004', 'PER012', DATE '2024-03-20', NULL, NULL, 2000, 11, '0', NULL, NULL, NULL, NULL);
INSERT INTO ACTE_PERSONNE (id, idacte, idpersonne, etat, iduser) VALUES ('APE008', 'ACT007', 'PER012', 11, '0');

-- ACT008 : CIN visée pour PER011 (COM003)
INSERT INTO ACTE (id, idtypeacte, idcommune, iddemandeur, dateacte, dateevenement, idlogement, montant, etat, iduser, dateexpiration, idacteprecedent, idactecible, designation)
VALUES ('ACT008', 'CIN', 'COM003', 'PER011', DATE '2024-04-05', NULL, NULL, 10000, 11, '0', DATE '2034-04-05', NULL, NULL, NULL);
INSERT INTO ACTE_PERSONNE (id, idacte, idpersonne, etat, iduser) VALUES ('APE009', 'ACT008', 'PER011', 11, '0');

-- ----------------------------------------------------------------------------
-- 10. MENU DYNAMIQUE APJ
-- ----------------------------------------------------------------------------
INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
VALUES ('MNDNCOMM', 'Commune', 'home', NULL, 10, 1, NULL);

INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
VALUES ('MNDNCOMM01', 'Actes', 'file', NULL, 1, 2, 'MNDNCOMM');
INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
VALUES ('MNDNCOMM0101', 'Liste', 'file', '/module.jsp?but=/Pages/Actes/Index.cshtml', 1, 3, 'MNDNCOMM01');
INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
VALUES ('MNDNCOMM0102', 'Saisie', 'file', '/module.jsp?but=/Pages/Actes/Saisie.cshtml', 2, 3, 'MNDNCOMM01');

INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
VALUES ('MNDNCOMM02', 'Personnes', 'user', NULL, 2, 2, 'MNDNCOMM');
INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
VALUES ('MNDNCOMM0201', 'Liste', 'user', '/module.jsp?but=/Pages/Personnes/Index.cshtml', 1, 3, 'MNDNCOMM02');
INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
VALUES ('MNDNCOMM0202', 'Saisie', 'user', '/module.jsp?but=/Pages/Personnes/Saisie.cshtml', 2, 3, 'MNDNCOMM02');

INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
VALUES ('MNDNCOMM03', 'Communes', 'folder', NULL, 3, 2, 'MNDNCOMM');
INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
VALUES ('MNDNCOMM0301', 'Liste', 'folder', '/module.jsp?but=/Pages/Communes/Index.cshtml', 1, 3, 'MNDNCOMM03');

INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
VALUES ('MNDNCOMM04', 'Fokontany', 'group', NULL, 4, 2, 'MNDNCOMM');
INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
VALUES ('MNDNCOMM0401', 'Liste', 'group', '/module.jsp?but=/Pages/Fokontany/Index.cshtml', 1, 3, 'MNDNCOMM04');

INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
VALUES ('MNDNCOMM05', 'Logements', 'home', NULL, 5, 2, 'MNDNCOMM');
INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
VALUES ('MNDNCOMM0501', 'Liste', 'home', '/module.jsp?but=/Pages/Logements/Index.cshtml', 1, 3, 'MNDNCOMM05');

INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
VALUES ('MNDNCOMM06', 'Tableau de bord', 'bar-chart', '/module.jsp?but=/Pages/Index.cshtml', 6, 2, 'MNDNCOMM');
INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
VALUES ('MNDNCOMM0601', 'Carte', 'map', '/module.jsp?but=/Pages/Carte.cshtml', 1, 3, 'MNDNCOMM06');

INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
VALUES ('MNDNCOMM07', 'Types d''acte', 'list', '/module.jsp?but=/Pages/TypeActes/Index.cshtml', 7, 2, 'MNDNCOMM');

INSERT INTO MENUDYNAMIQUE (ID, LIBELLE, ICONE, HREF, RANG, NIVEAU, ID_PERE)
VALUES ('MNDNCOMM08', 'Saisie Residence', 'list', '/module.jsp?but=/Pages/Residence/Saisie.cshtml', 7, 2, 'MNDNCOMM');

INSERT INTO USERMENU (ID, REFUSER, IDMENU, IDROLE, CODESERVICE, CODEDIR, INTERDIT)
SELECT 'UMECOMM_' || ID, '*', ID, NULL, NULL, NULL, 0
FROM MENUDYNAMIQUE
WHERE ID LIKE 'MNDNCOMM%';

INSERT INTO USERMENU1707 (ID, REFUSER, IDMENU, IDROLE, CODESERVICE, CODEDIR, INTERDIT)
SELECT 'UMECOMM1707_' || ID, '*', ID, NULL, NULL, NULL, 0
FROM MENUDYNAMIQUE
WHERE ID LIKE 'MNDNCOMM%';

COMMIT;