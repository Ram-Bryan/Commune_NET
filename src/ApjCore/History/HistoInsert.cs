using System;
using System.Data.Common;
using ApjCore.Bean;

namespace ApjCore.Historique
{
    /// <summary>Portage de historique.HistoInsert.</summary>
    public class HistoInsert : MapHistorique
    {
        internal string remarque;
        internal string fiche;

        public HistoInsert()
        {
            setNomTable("HISTOINSERT");
        }

        public override void construirePK(DbConnection c)
        {
            setNomTable("HISTORIQUE");
            preparePk("EX", "getSeqHistorique");
            setIdHistorique(makePK(c));
        }

        public static int ajoutRemarque(string idObjet, string ajoutRemarque, DbConnection c)
        {
            string req = "update histoinsert set remarque=remarque||' " + ajoutRemarque + "' where refobjet='" + idObjet + "'";
            using (DbCommand st = c.CreateCommand())
            {
                st.CommandText = req;
                return st.ExecuteNonQuery();
            }
        }

        public static void ajoutRemarqueBatch(string idObjet, string ajoutRemarque, DbCommand st)
        {
            string req = "update histoinsert set remarque=remarque||' " + ajoutRemarque + "' where refobjet='" + idObjet + "'";
            st.CommandText = req;
            st.ExecuteNonQuery();
        }

        public override string getTuppleID() { return getIdHistorique(); }
        public override string getAttributIDName() { return "idHistorique"; }

        public HistoInsert(string objet, string action, string refUser, string refObje)
        {
            setNomTable("HISTOINSERT");
            setNomProcedureSequence("GETSEQ_HistoInsert");
            setLonguerClePrimaire(10);
            setIdHistorique(makePK());
            setDateHistorique(Utilitaire.Utilitaire.dateDuJourSql());
            setHeure(Utilitaire.Utilitaire.heureCourante());
            setAction(action);
            setIdUtilisateur(refUser);
            setRefObjet(refObje);
            setObjet(objet);
        }

        public HistoInsert(string objet, string action, string refUser, string refObje, DbConnection c)
        {
            setNomTable("HISTOINSERT");
            setNomProcedureSequence("GETSEQ_HistoInsert");
            setLonguerClePrimaire(10);
            setIdHistorique(makePK(c));
            setDateHistorique(Utilitaire.Utilitaire.dateDuJourSql());
            setHeure(Utilitaire.Utilitaire.heureCourante());
            setAction(action);
            setIdUtilisateur(refUser);
            setRefObjet(refObje);
            setObjet(objet);
        }

        public string getRemarque()
        {
            if (remarque != null)
            {
                remarque = remarque.Replace("null", "");
            }
            return remarque;
        }

        public void setRemarque(string remarque) { this.remarque = remarque; }

        public override bool isSynchro() { return true; }

        public string getFiche() { return fiche; }
        public void setFiche(string fiche) { this.fiche = fiche; }
    }
}
