using System;
using System.Data.Common;
using ApjCore.Utilitaire;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.UnionIntraTable.</summary>
    public class UnionIntraTable : ClassMAPTable
    {
        public string id { get; set; }
        public string id1 { get; set; }
        public string id2 { get; set; }
        public string remarque { get; set; }
        public double montantMere { get; set; }
        public int etat { get; set; }
        public string nomClasse1 { get; set; }
        public string nomClasse2 { get; set; }
        public ClassMAPTable[] liste1 { get; set; }
        public ClassMAPTable[] liste2 { get; set; }

        public UnionIntraTable()
        {
        }

        public UnionIntraTable(string nomTable, string ide, string id1e, string id2e, string remarqueE, double montantE, int eta)
        {
            setNomTable(nomTable);
            setId(ide);
            setId1(id1e);
            setId2(id2e);
            setRemarque(remarqueE);
            setMontantMere(montantE);
            setEtat(eta);
        }

        public UnionIntraTable(string nomTable, string id1e, string id2e, string remarqueE, string montantE)
        {
            setNomTable(nomTable);
            setId1(id1e);
            setId2(id2e);
            setRemarque(remarqueE);
            setMontantMere(montantE);
            setEtat(0);
            CaractTable ct = (CaractTable)new CaractTableUtil().rechercher(2, nomTable)[0];
            setIndicePk(ct.getNomSeq());
            setNomProcedureSequence(ct.getNomProc());
            setId(makePK());
        }

        public UnionIntraTable(string nomTable, string id1e, string id2e, string remarqueE, string montantE, DbConnection c)
        {
            setNomTable(nomTable);
            setId1(id1e);
            setId2(id2e);
            setRemarque(remarqueE);
            setMontantMere(montantE);
            setEtat(0);
            CaractTable ct = (CaractTable)new CaractTableUtil().rechercher(2, nomTable, c)[0];
            setIndicePk(ct.getNomSeq());
            setNomProcedureSequence(ct.getNomProc());
            setId(makePK());
        }

        public UnionIntraTable(string nomTable, string id)
        {
            setNomTable(nomTable);
            setId(id);
        }

        public UnionIntraTable(string nomTable, string ide, string id1e, string id2e, string remarqueE, string montantE, string eta)
        {
            setNomTable(nomTable);
            setId(ide);
            setId1(id1e);
            setId2(id2e);
            setRemarque(remarqueE);
            setMontantMere(montantE);
            setEtat(Utilitaire.Utilitaire.stringToInt(eta));
        }

        public UnionIntraTable(string ide, string id1e, string id2e, string remarqueE, double montantE, int eta)
        {
            setId(ide);
            setId1(id1e);
            setId2(id2e);
            setRemarque(remarqueE);
            setMontantMere(montantE);
            setEtat(eta);
        }

        public UnionIntraTable(string ide, string id1e, string id2e, string remarqueE, double montantE, string eta)
        {
            setId(ide);
            setId1(id1e);
            setId2(id2e);
            setRemarque(remarqueE);
            setMontantMere(montantE);
            setEtat(Utilitaire.Utilitaire.stringToInt(eta));
        }

        public UnionIntraTable(string nomTable, string nomProcedure, string suff, string id1e, string id2e, string remarqueE, double montantE, int eta)
        {
            setNomTable(nomTable);
            setNomProcedureSequence(nomProcedure);
            setIndicePk(suff);
            id = makePK();
            setId1(id1e);
            setId2(id2e);
            setRemarque(remarqueE);
            setMontantMere(montantE);
            setEtat(eta);
        }

        public UnionIntraTable(string nomTable, string nomProcedure, string suff, string id1e, string id2e, string remarqueE, string montantE, string eta)
        {
            setNomTable(nomTable);
            setNomProcedureSequence(nomProcedure);
            setIndicePk(suff);
            id = makePK();
            setId1(id1e);
            setId2(id2e);
            setRemarque(remarqueE);
            setMontantMere(montantE);
            setEtat(Utilitaire.Utilitaire.stringToInt(eta));
        }

        public UnionIntraTable(string nomTable, string nomProcedure, string suff, string id1e, string id2e, string remarqueE, double montantE, int eta, DbConnection c)
        {
            setNomTable(nomTable);
            setNomProcedureSequence(nomProcedure);
            setIndicePk(suff);
            id = makePK(c);
            setId1(id1e);
            setId2(id2e);
            setRemarque(remarqueE);
            setMontantMere(montantE);
            setEtat(eta);
        }

        public UnionIntraTable(string nomTable, string id1e, string id2e, string remarqueE, string montantE, string seq)
        {
            setNomTable(nomTable);
            setId1(id1e);
            setId2(id2e);
            setRemarque(remarqueE);
            setMontantMere(montantE);
            setEtat(1);
            setIndicePk(seq);
        }

        public override string getAttributIDName() { return "id"; }
        public override string getTuppleID() { return getId(); }

        public void setId(string id) { this.id = id; }
        public string getId() { return id; }

        public void setId1(string id1) { this.id1 = id1; }
        public string getId1() { return id1; }

        public void setId2(string id2) { this.id2 = id2; }
        public string getId2() { return id2; }

        public void setRemarque(string remarque) { this.remarque = remarque; }
        public string getRemarque() { return remarque; }

        public void setMontantMere(double montantMere) { this.montantMere = montantMere; }
        public void setMontantMere(string montantMere)
        {
            if (!string.IsNullOrEmpty(montantMere))
            {
                this.montantMere = Utilitaire.Utilitaire.stringToDouble(montantMere);
            }
        }
        public double getMontantMere() { return montantMere; }
        public string getMontantMereLettre() { return Utilitaire.Utilitaire.formaterAr(getMontantMere()); }

        public void setEtat(int etat) { this.etat = etat; }
        public int getEtat() { return etat; }

        public bool estIlModifiable() { return getEtat() < 9; }

        public string getEtatLettre()
        {
            if (etat == 0) return "cree";
            if (etat == 1) return "valide";
            return "-";
        }

        public ClassMAPTable getObjet1(string nomTable, DbConnection c, string aW)
        {
            bool estOuvert = false;
            try
            {
                if (c == null)
                {
                    c = new UtilDB().GetConn();
                    estOuvert = true;
                }
                ClassMAPTable crt = (ClassMAPTable)Activator.CreateInstance(Type.GetType(nomClasse1));
                crt.setValChamp(crt.getAttributIDName(), getTuppleID());
                if (!string.IsNullOrEmpty(nomTable))
                {
                    crt.setNomTable(nomTable);
                }
                object[] retour = CGenUtil.rechercher(crt, null, null, c, aW);
                return retour.Length > 0 ? (ClassMAPTable)retour[0] : null;
            }
            finally
            {
                if (estOuvert && c != null)
                {
                    c.Close();
                }
            }
        }

        public ClassMAPTable getObjet2(string nomTable, DbConnection c, string aW)
        {
            bool estOuvert = false;
            try
            {
                if (c == null)
                {
                    c = new UtilDB().GetConn();
                    estOuvert = true;
                }
                ClassMAPTable crt = (ClassMAPTable)Activator.CreateInstance(Type.GetType(nomClasse2));
                crt.setValChamp(crt.getAttributIDName(), getTuppleID());
                if (!string.IsNullOrEmpty(nomTable))
                {
                    crt.setNomTable(nomTable);
                }
                object[] retour = CGenUtil.rechercher(crt, null, null, c, aW);
                return retour.Length > 0 ? (ClassMAPTable)retour[0] : null;
            }
            finally
            {
                if (estOuvert && c != null)
                {
                    c.Close();
                }
            }
        }

        public ClassMAPTable[] getLiaisonMeme1(string nomtable, DbConnection c, string aW)
        {
            ClassMAPTable[] listeMeme1 = getMemeId1(null, c);
            ClassMAPTable crt = (ClassMAPTable)Activator.CreateInstance(Type.GetType(nomClasse2));
            if (!string.IsNullOrEmpty(nomTable))
            {
                crt.setNomTable(nomTable);
            }
            string apresW = Utilitaire.Utilitaire.getAWhereIn(listeMeme1, crt.getAttributIDName(), id2) + " " + aW;
            return (ClassMAPTable[])CGenUtil.rechercher(crt, null, null, c, apresW);
        }

        public ClassMAPTable[] getLiaisonMeme2(string nomtable, DbConnection c, string aW)
        {
            ClassMAPTable[] listeMeme2 = getMemeId2(null, c);
            ClassMAPTable crt = (ClassMAPTable)Activator.CreateInstance(Type.GetType(nomClasse1));
            if (!string.IsNullOrEmpty(nomTable))
            {
                crt.setNomTable(nomTable);
            }
            string apresW = Utilitaire.Utilitaire.getAWhereIn(listeMeme2, crt.getAttributIDName(), id1) + " " + aW;
            return (ClassMAPTable[])CGenUtil.rechercher(crt, null, null, c, apresW);
        }

        public UnionIntraTable[] getMemeId2(string nomTable, DbConnection c)
        {
            if (getId2() == null)
            {
                return null;
            }
            return getMemeId2(getId2(), nomTable, c);
        }

        public UnionIntraTable[] getMemeId1(string nomTable, DbConnection c)
        {
            if (getId1() == null)
            {
                return null;
            }
            return getMemeId1(getId1(), nomTable, c);
        }

        public static UnionIntraTable[] getMemeId2(string i2, string nomTable, DbConnection c)
        {
            UnionIntraTable crt = new UnionIntraTable();
            crt.setNomTable(nomTable);
            crt.setId2(i2);
            return (UnionIntraTable[])CGenUtil.rechercher(crt, null, null, c, "");
        }

        public static UnionIntraTable[] getMemeId1(string i1, string nomTable, DbConnection c)
        {
            UnionIntraTable crt = new UnionIntraTable();
            crt.setNomTable(nomTable);
            crt.setId1(i1);
            return (UnionIntraTable[])CGenUtil.rechercher(crt, null, null, c, "");
        }

        public static string updateMontantMere(string nomTable, string id1, string id2, string montant, DbConnection c)
        {
            UnionIntraTableUtil uti = new UnionIntraTableUtil();
            uti.setNomTable(nomTable);
            UnionIntraTable[] ui = (UnionIntraTable[])uti.rechercher(2, id1);
            if (ui.Length > 0 && !ui[0].estIlModifiable())
            {
                throw new Exception("Mappage deja valide");
            }
            string rek = "update " + nomTable + "  set montantMere=" + montant + " where id1='" + id1 + "' and id2='" + id2 + "'";
            using (DbCommand st = c.CreateCommand())
            {
                st.CommandText = rek;
                st.ExecuteNonQuery();
            }
            return id1;
        }

        public static string updateMontantMere(string nomTable, string id1, string id2, string montant)
        {
            using (DbConnection c = new UtilDB().GetConn())
            {
                return updateMontantMere(nomTable, id1, id2, montant, c);
            }
        }

        public static string updateMontantMerePrev(string nomTable, string id1, string id2, string montant, DbConnection c)
        {
            UnionIntraTableUtil uti = new UnionIntraTableUtil();
            uti.setNomTable(nomTable);
            string rek = "update " + nomTable + "  set montantMere=" + montant + " where id1='" + id1 + "' and id='" + id2 + "'";
            using (DbCommand st = c.CreateCommand())
            {
                st.CommandText = rek;
                st.ExecuteNonQuery();
            }
            return id1;
        }
    }
}
