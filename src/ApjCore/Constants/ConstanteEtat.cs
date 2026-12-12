using System;

namespace ApjCore.Constante
{
    /// <summary>
    /// Fusion des classes Java utilitaire.ConstanteEtat et constante.ConstanteEtat.
    /// Toutes les constantes et getters du bytecode d'origine sont conservés.
    /// </summary>
    public static class ConstanteEtat
    {
        public const string journalConstatation = "46";
        public const int etatNotificationLue = 2;
        public const int etatNotificationNonLue = 1;
        public const int etatTVAPaye = 8;
        public const int etatPrivilegerRetourRelance = 2;
        public const int etatRadie = 2;
        public const int etatDossierAnnuler = -1;
        public const int etatAnnuler = 0;
        public const int etatEnAttente = 7;
        public const int etatCreer = 1;
        public const int etatMedicamentNonLivre = 1;
        public const int etatMedicamentLivre = 2;
        public const int etatDossierRecue = 2;
        public const int constanteEtatFinaliser = 4;
        public const int etatSituationdroitSuspendue = 8;
        public const int etatSituationdroitBloquer = 9;
        public const int etatCloture = 9;
        public const int etatOvCloture = 9;
        public const int etatTefCloture = 9;
        public const int etatTefRejeter = 10;
        public const int etatRejeter = 10;
        public const int etatObjetRejeter = 10;
        public const int etatRejetSupOp = 10;
        public const int etatObjetValider = 11;
        public const int etatImmoCondamne = 20;
        public const int etatImmoCede = 30;
        public const int etatValider = 11;
        public const int etatValiderSupOp = 11;
        public const int etatValiderSupOv = 11;
        public const int etatValiderSupTef = 11;
        public const int etatEcritureValider = 11;
        public const int etatSituationdroitOK = 11;
        public const int etatOpInclusOvCree = 12;
        public const int etatEcritureGenerer = 15;
        public const int etatEcritureCessionGenerer = 16;
        public const int etatDemandePriseEnChargeDejaPrise = 17;
        public const int etatDemandeConsultationDejaConsulte = 17;
        public const int etatSituationdroitRappel = 18;
        public const int etatOpInclusOvCloture = 19;
        public const int etatTefEnCasOvCloturer = 19;
        public const int etatOpInclusOvRejeter = 20;
        public const int etatTefEnCasOpRejeter = 20;
        public const int etatDnok = 21;
        public const int etatOpInclusOvValide = 21;
        public const int etatExpedition = 21;
        public const int etatTefEnCasOpValider = 21;
        public const int etatFinPlacement = 22;
        public const int etatSituationdroitSuspensionAutoPMD = 28;
        public const int etatTefEnCasOvRejeter = 30;
        public const int etatTefEnCasOvValider = 31;
        public const int etatSituationdroitSuspensionAutoBAF = 38;
        public const int etatTalonDNOk = 41;
        public const int etatTalonVentillationValider = 21;
        public const int etatSituationdroitSuspensionAutoCIE = 48;
        public const int etatPaye = 51;
        public const int etatTefFictif = 61;
        public const int etatEcritureContre = 100;
        public const int etatPensSusp = 8;
        public const int etatDemandeEnvoye = 3;
        public const int etatDemandeRecue = 5;
        public const int etatDemandeVise = 7;
        public const int etatDemandeLivre = 9;
        public const int etatDemandeAccepte = 11;
        public const int etatDemandeLivraisonPrepare = 3;
        public const int etatDemandeLivraisonEnvoye = 5;
        public const int etatDemandeLivraisonRecue = 11;
        public const int etatProforma = 8;
        public const int etatBCTefCreer = 17;
        public const int etatOvInclusTitreValider = 21;
        public const int etatOvInclusTitreRejeter = 20;
        public const int etatOvInclusTitreCree = 12;
        public const int etatOpInclusTitreRejeter = 30;
        public const int etatOpInclusTitreValider = 31;
        public const int etatOpRecuParLeBeneficiaire = 31;
        public const int etatOpMdpEspeceVerifier = 13;
        public const int etatOpMdpEspeceValiderService = 23;
        public const int etatEditionRecalculee = 15;
        public const int etatEditionCloturee = 19;
        public const string changement_indice = "TYD000005";
        public const int etatSTCCreer = 24;
        public const int etatSTCPayer = 34;
        public const int etatRappelGenerer = 44;
        public const int etatDebauche = -2;
        public const string compteTva = "4456100";
        public const int etatValideNonApprouve = 5;
        public const string JournalReportNouveau = "COMP000015";
        public const int etatconsulte = 21;
        public const int etatterminerdocteur = 12;
        public const int niveauinfirmiere = 2;
        public const int niveaudocteur = 3;
        public const int etatReverser = 15;
        public const int etatOpMdpEspeceValiderSup = 33;
        public const int etatOpInclusTitreCreer = 32;
        public const int etatOpRetournee = 41;
        public const int etatOvValideSmsEnvoye = 61;
        public const int etatTefInclusTitreValider = 41;
        public const int etatTefInclusTitreRejeter = 40;
        public const int etatVehiculeDisponible = 0;
        public const int etatVehiculeMaintenance = 1;
        public const int etatVehiculeEnDeplacement = 2;
        public const int etatPlanningEntretienNonRealise = 0;
        public const int etatPlanningEntretienRealise = 1;
        public const int etatImmoRemiseMagasin = 16;
        public const int paiePersonnelDebauche = 12;
        public const int paiePersonnelDeces = 13;
        public const int paiePersonnelDemission = 14;
        public const int paiePersonnelRenvoi = 15;
        public const int paiePersonnelRetraite = 16;
        public const int paiePersonnelSuspension = 17;
        public const int paieRubriqueCreer = 1;
        public const int paieRubriqueValider = 11;
        public const int paieRubriqueAnnuler = 0;
        public const int etatretourner = 16;
        public const int etatReleveConstater = 20;
        public const int etatRDeclarationConstater = 20;
        public const int etatORPaye = 20;
        public const int etatCmViseParDg = 9;
        public const int etatCmViseParDc = 11;
        public const int etatCmEnregistre = 15;
        public const int etatJournalFermer = 15;
        public const int etatGrandLivreDejaRepporte = 15;
        public const int etatDossierRetourne = 8;
        public const int etatTVACloturee = 9;
        public const int etatArchiveDetruiser = 0;
        public const int Etatdispatcher = 12;
        public const int etatNonRecue = -1;
        public const int etatEvalue = 9;
        public const int etatCourrierRetourner = 30;
        public const int etatCourrierRecu = 31;
        public const int etatCourrierEntrant = 21;
        public const int etatCourrierSortant = 20;
        public const int etatOpRepayer = -1;
        public const int etatFormationRealise = 12;
        public const int etatDossierValider = 9;
        public const int etatRenteRadier = 3;
        public const int etatLivreDisponible = 11;
        public const int etatLivreIndisponible = 12;
        public const int etatSupprimer = -11;
        public const int etatCongeDemandeApprouve = 9;
        public const int etatMissionTermine = 21;
        public const int etatMissionApprouve = 9;
        public const int etatChequeVerse = 6;
        public const int etatVerse = 31;
        public const int etatOrdoFait = 12;
        public const int etatFait = 10;
        public const int etatLivraison = 20;
        public const int etatEncoursPayement = 30;
        public const int cloture = 9;
        public const int fait = 10;
        public const int valider = 11;
        public const int payer = 40;
        public const int livrer = 20;
        public const int effectuer = 12;
        public const int etatRembourser = 5;
        public const int etatAnnulerPayer = 6;
        public const int etatACloturer = 8;
        public const int etatALivrer = 12;
        public const string etatreport = "5";
        public const int etatVoarayCuisinier = 10;
        public const int ingdisponible = 11;
        public const int ingindisponible = 1;
        public const int updateEtat = -1;
        public const int enCours = 3;
        public const int payerAvance = 30;
        public const int etatDemandeRechargeCarteValiderSup = 110;
        public const int etatImmoAttribuer = 17;
        public const int etatRejetSupOv = 10;
        public const int etatEnvoye = 21;
        public const int etatRecu = 31;

        public static int getEtatReverser() { return 15; }
        public static int getNiveaudocteur() { return 3; }
        public static int getNiveauinfirmiere() { return 2; }
        public static int getEtatterminerdocteur() { return 12; }
        public static int getEtatconsulte() { return 21; }
        public static string getJournalReportNouveau() { return JournalReportNouveau; }
        public static string getCompteTVA() { return compteTva; }
        public static int getEtatEditionCloturee() { return 19; }
        public static string getChangement_indice() { return changement_indice; }
        public static int getEtatSTCCreer() { return 24; }
        public static int getEtatSTCPayer() { return 34; }
        public static int getEtatOpMdpEspeceVerifier() { return 13; }
        public static int getEtatOpMdpEspeceValiderService() { return 23; }
        public static int getEtatOpMdpEspeceValiderSup() { return 33; }
        public static int getEtatOpRecuParLeBeneficiaire() { return 31; }
        public static int getEtatOpRetournee() { return 41; }
        public static int getEtatOrdoFait() { return 12; }
        public static int getEtatChequeVerse() { return 6; }
        public static int getEtatCourrierRetourner() { return 30; }
        public static int getEtatTVACloturee() { return 9; }
        public static int getEtatCongeDemandeApprouve() { return 9; }
        public static int getEtatMissionApprouve() { return 9; }
        public static int getEtatDossierValider() { return 9; }
        public static int getEtatCourrierRecu() { return 31; }
        public static int getEtatPrivilegerRetourRelance() { return 2; }
        public static int getEtatEvalue() { return 9; }
        public static int getEtatGrandLivreDejaRepporte() { return 15; }
        public static int getEtatJournalFermer() { return 15; }
        public static int getEtatCmViseParDg() { return 9; }
        public static int getEtatCmViseParDc() { return 11; }
        public static int getEtatCmEnregistre() { return 15; }
        public static int getEtatReleveConstater() { return 20; }
        public static int getEtatImmoRemiseMagasin() { return 16; }
        public static int getEtatDemandeLivre() { return 9; }
        public static int getEtatDemandeAccepte() { return 11; }
        public static int getEtatDemandeLivraisonPrepare() { return 3; }
        public static int getEtatDemandeLivraisonEnvoye() { return 5; }
        public static int getEtatDemandeLivraisonRecue() { return 11; }
        public static int getEtatDemandeEnvoye() { return 3; }
        public static int getEtatDemandeRecue() { return 5; }
        public static int getEtatDemandeVise() { return 7; }
        public static int getEtatTefInclusTitreValider() { return 41; }
        public static int getEtatTefInclusTitreRejeter() { return 40; }
        public static int getEtatOpInclusTitreRejeter() { return 30; }
        public static int getEtatOpInclusTitreValider() { return 31; }
        public static int getEtatOpInclusTitreCreer() { return 32; }
        public static int getEtatOvInclusTitreValider() { return 21; }
        public static int getEtatOvInclusTitreRejeter() { return 20; }
        public static int getEtatOvInclusTitreCree() { return 12; }
        public static int getEtatPensSusp() { return 8; }
        public static int getEtatImmoCondamne() { return 20; }
        public static int getEtatImmoCede() { return 30; }
        public static int getEtatMedicamentLivre() { return 2; }
        public static int getEtatMedicamentNonLivre() { return 1; }
        public static int getEtatEcritureContre() { return 100; }
        public static int getEtatDossierRecue() { return 2; }
        public static int getEtatPaye() { return 51; }
        public static int getEtatTalonDNOk() { return 41; }
        public static int getEtatEcritureCessionGenerer() { return 16; }
        public static int getEtatDemandePriseEnChargeDejaPrise() { return 17; }
        public static int getEtatDemandeConsultationDejaConsulte() { return 17; }
        public static int getEtatImmoAttribuer() { return 17; }
        public static int getEtatDnok() { return 21; }
        public static int getEtatEcritureGenerer() { return 15; }
        public static int getEtatCreer() { return 1; }
        public static int getEtatInterviewe() { return 7; }
        public static int getEtatPlanifie() { return 17; }
        public static int getEtatRejeter() { return 10; }
        public static int getEtatObjetRejeter() { return 10; }
        public static int getEtatEcritureValider() { return 11; }
        public static int getEtatSituationdroitOK() { return 11; }
        public static int getEtatSituationdroitSuspendue() { return 8; }
        public static int getEtatSituationdroitBloquer() { return 9; }
        public static int getEtatSituationdroitRappel() { return 18; }
        public static int getEtatTefEnCasOvCloturer() { return 19; }
        public static int getEtatTefEnCasOvValider() { return 31; }
        public static int getEtatTefRejeter() { return 10; }
        public static int getEtatObjetValider() { return 11; }
        public static int getEtatTefEnCasOvRejeter() { return 30; }
        public static int getEtatAnnuler() { return 0; }
        public static int getEtatTefEnCasOpValider() { return 21; }
        public static int getEtatValiderSupOp() { return 11; }
        public static int getEtatCloture() { return 9; }
        public static int getEtatTefCloture() { return 9; }
        public static int getEtatTefEnCasOpRejeter() { return 20; }
        public static int getEtatOpInclusOvCree() { return 12; }
        public static int getEtatOpInclusOvCloture() { return 19; }
        public static int getEtatOvCloture() { return 9; }
        public static int getEtatOpInclusOvRejeter() { return 20; }
        public static int getEtatRejetSupOv() { return 10; }
        public static int getEtatOpInclusOvValide() { return 21; }
        public static int getEtatValiderSupOv() { return 11; }
        public static int getEtatValiderSupTef() { return 11; }
        public static int getEtatRejetSupOp() { return 10; }
        public static int getEtatValider() { return 11; }
        public static int getEtatSituationdroitSuspensionAutoPMD() { return 28; }
        public static int getEtatFinPlacement() { return 22; }
        public static int getEtatTefFictif() { return 61; }
        public static int getEtatSituationdroitSuspensionAutoBAF() { return 38; }
        public static int getEtatSituationdroitSuspensionAutoCIE() { return 48; }
        public static int getEtatEnAttente() { return 7; }
        public static int getEtatProforma() { return 8; }
        public static int getEtatVehiculeDisponible() { return 0; }
        public static int getEtatVehiculeMaintenance() { return 1; }
        public static int getEtatVehiculeEnDeplacement() { return 2; }
        public static int getEtatTalonVentillationValider() { return 21; }
        public static int getConstanteEtatFinaliser() { return 4; }
        public static int getEtatBCTefCreer() { return 17; }
        public static int getEtatPlanningEntretienNonRealise() { return 0; }
        public static int getEtatPlanningEntretienRealise() { return 1; }
        public static int getEtatretourner() { return 16; }
        public static int getEtatRadie() { return 2; }
        public static int getEtatDossierRetourne() { return 8; }
        public static int getEtatArchiveDetruiser() { return 0; }
        public static int getEtatdispatcher() { return 12; }
        public static int getEtatLivreDisponible() { return 11; }
        public static int getEtatLivreIndisponible() { return 12; }
        public static int getEtatPretRetour() { return 100; }
        public static int getEtatDebauche() { return -2; }
        public static int getEtatRDeclarationConstater() { return 20; }
        public static int getEtatMissionTermine() { return 21; }
        public static int getEtatCourrierEntrant() { return 21; }
        public static int getEtatCourrierSortant() { return 20; }
        public static int getEtatORPaye() { return 20; }
        public static int getEtatNotificationLue() { return 2; }
        public static int getEtatNotificationNonLue() { return 1; }
        public static int getEtatRappelGenerer() { return 44; }
        public static int getEtatEditionRecalculee() { return 15; }
        public static int getEtatValideNonApprouve() { return 5; }
        public static int getPayerAvance() { return 30; }
        public static int getEnCours() { return 3; }
        public static int getIngdisponible() { return 11; }
        public static int getIngindisponible() { return 1; }
        public static int getEtatVoarayCuisinier() { return 10; }
        public static int getEtatRembourser() { return 5; }
        public static int getEtatAnnulerPayer() { return 6; }
        public static int getEtatACloturer() { return 8; }
        public static int getEtatALivrer() { return 12; }
        public static string getEtatreport() { return etatreport; }
        public static int getEffectuer() { return 12; }
        public static int getCloture() { return 9; }
        public static int getFait() { return 10; }
        public static int getValider() { return 11; }
        public static int getPayer() { return 40; }
        public static int getLivrer() { return 20; }
        public static int getEtatFait() { return 10; }
        public static int getEtatLivraison() { return 20; }
        public static int getEtatEncoursPayement() { return 30; }

        public static string getSignificationSituationDroit(int situation)
        {
            if (situation == 28 || situation == 38 || situation == 48) return "Suspension automatique";
            if (situation == 11) return "Situation ok";
            if (situation == 8) return "Suspendue";
            if (situation == 9) return "Bloquée";
            if (situation == 18) return "Rappel";
            return "";
        }

        public static string etatToChaine(string valeur)
        {
            int val = ApjCore.Utilitaire.Utilitaire.stringToInt(valeur);
            if (val == getEtatAnnuler()) return "<b style='color:orange'>ANNUL&Eacute;(E)</b>";
            if (val == getEtatCloture()) return "<b style='color:blue'>CLOTUR&Eacute;(E)</b>";
            if (val == getEtatDebauche()) return "<b style='color:grey'>DEBAUCH&Eacute;(E)</b>";
            if (val == getEtatEditionCloturee()) return "<b style='color:blue'>CL&Ocirc;TUR&Eacute;E</b>";
            if (val == getEtatEditionRecalculee()) return "<b style='color:grey'>RECALCUL&Eacute;E</b>";
            if (val >= getEtatValider()) return "<b style='color:green'>VIS&Eacute;(E)</b>";
            if (val >= getEtatEnAttente()) return "<b style='color:red'>VIS&Eacute;(E)</b>";
            if (val >= getEtatPaye()) return "<b style='color:red'>PAY&Eacute;(E)</b>";
            if (val == getEtatRejeter()) return "<b style='color:red'>REJET&Eacute;(E)</b>";
            if (val == getEtatCreer()) return "<b style='color:lightskyblue'>CR&Eacute;&Eacute;(E)</b>";
            if (val == getEtatEcritureGenerer()) return "<b>ECRITURE ACQUISITION GENER&Eacute;(E)</b>";
            if (val == getEtatEcritureCessionGenerer()) return "<b>ECRITURE CESSION GENER&Eacute;(E)</b>";
            if (val == getEtatDemandeConsultationDejaConsulte()) return "<b>CONSULTATION GENER&Eacute;E POUR CETTE DEMANDE</b>";
            if (val == getEtatMedicamentLivre()) return "<b>Livr&eacute;</b>";
            if (val == getEtatMedicamentNonLivre()) return "<b>Non Livr&eacute;</b>";
            if (val == getEtatFinPlacement()) return "<b>Cl&ocirc;tur&eacute;</b>";
            if (val == getEtatRappelGenerer()) return "<b style='color:blue'>RAPPEL GENER&Eacute;</b>";
            if (val == getEtatretourner()) return "<b style='color:blue'>Retourn&eacute;/Rendu</b>";
            if (val == getEtatTalonDNOk()) return "<b style='color:blue'>TALON DN OK</b>";
            return "<b>AUTRE</b>";
        }
    }
}
