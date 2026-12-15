-- ============================================================================
-- MIGRATION — certification / légalisation et personnes héritées
-- À exécuter une seule fois sur une base existante créée avant la correction.
-- Les certifications et légalisations reprennent toutes les personnes de
-- l'acte cible (§5.8) : PERSONNESMAX ne doit donc pas les limiter à une seule.
-- ============================================================================
UPDATE TYPE_ACTE
   SET personnesmax = NULL
 WHERE id IN ('CERTIFICATION', 'LEGALISATION');

COMMIT;
