using System;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.TypeObjetSupprime.</summary>
    public class TypeObjetSupprime : ClassMAPTable
    {
        private const long serialVersionUID = -253144357449988256L;
        public string ID { get; set; }
        public string HEURE { get; set; }
        public string RMQ { get; set; }
        public string IDOBJET { get; set; }
        public DateTime? DATY { get; set; }
        public string IDUTILISATEUR { get; set; }

        public TypeObjetSupprime()
        {
        }

        public TypeObjetSupprime(string nomtable, string nomProcedure, string suff, string idobjet, string iduser, DateTime? daty, string heure, string rmq)
        {
            setNomTable(nomtable);
            setNomProcedureSequence(nomProcedure);
            setIndicePk(suff);
            ID = makePK();
            setIDOBJET(idobjet);
            setIDUTILISATEUR(iduser);
            setDATY(daty);
            setHEURE(heure);
            setRMQ(rmq);
        }

        public TypeObjetSupprime(string nomtable, string id, string idobjet, string iduser, DateTime? daty, string heure, string rmq)
        {
            setID(id);
            setNomTable(nomtable);
            setIDOBJET(idobjet);
            setIDUTILISATEUR(iduser);
            setDATY(daty);
            setHEURE(heure);
            setRMQ(rmq);
        }

        public TypeObjetSupprime(string id, string idobjet, string iduser, DateTime? daty, string rmq, string utilBDD)
        {
            setID(id);
            setIDOBJET(idobjet);
            setIDUTILISATEUR(iduser);
            setDATY(daty);
            setRMQ(rmq);
        }

        public override string getAttributIDName() { return "ID"; }
        public override string getTuppleID() { return ID; }

        public void setDATY(DateTime? DATY)
        {
            this.DATY = DATY ?? Utilitaire.Utilitaire.dateDuJourSql();
        }

        public void setID(string ID) { this.ID = ID; }
        public void setIDOBJET(string IDOBJET) { this.IDOBJET = IDOBJET; }
        public void setIDUTILISATEUR(string IDUTILISATEUR) { this.IDUTILISATEUR = IDUTILISATEUR; }
        public void setRMQ(string RMQ) { this.RMQ = string.IsNullOrEmpty(RMQ) ? "-" : RMQ; }

        public string getRMQ() { return RMQ; }
        public string getIDUTILISATEUR() { return IDUTILISATEUR; }
        public string getIDOBJET() { return IDOBJET; }
        public string getID() { return ID; }
        public string getHEURE() { return HEURE; }
        public DateTime? getDATY() { return DATY; }

        public void setHEURE(string HEURE)
        {
            this.HEURE = string.IsNullOrEmpty(HEURE) || DATY == null ? Utilitaire.Utilitaire.heureCourante() : HEURE;
        }
    }
}
