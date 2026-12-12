using System;
using ApjCore.Bean;

namespace ApjCore.Historique
{
    /// <summary>Portage de historique.AnnulationUtilisateur.</summary>
    public class AnnulationUtilisateur : ClassMAPTable
    {
        public string idAnnulationUser { get; set; }
        public int refUser { get; set; }
        public DateTime? daty { get; set; }

        public AnnulationUtilisateur(string id, string reference, DateTime? dat)
        {
            setIdAnnulationUser(id);
            setRefUser(reference);
            setDaty(dat);
            setNomTable("AnnulationUtilisateur");
        }

        public AnnulationUtilisateur(string reference, DateTime? dat)
        {
            setIndicePk("ANU");
            setNomProcedureSequence("GET_SEQ_ANNULATIONUTILISATEUR");
            setIdAnnulationUser(makePK());
            setRefUser(reference);
            setDaty(dat);
            setNomTable("AnnulationUtilisateur");
        }

        public AnnulationUtilisateur(string reference, string dat)
        {
            setIndicePk("ANU");
            setNomProcedureSequence("GET_SEQ_ANNULATIONUTILISATEUR");
            setIdAnnulationUser(makePK());
            setRefUser(reference);
            if (string.IsNullOrEmpty(dat))
            {
                setDaty(Utilitaire.Utilitaire.dateDuJourSql());
            }
            else
            {
                setDaty(Utilitaire.Utilitaire.string_date("dd/MM/yyyy", dat));
            }
            setNomTable("AnnulationUtilisateur");
        }

        public AnnulationUtilisateur(string reference)
        {
            setIndicePk("ANU");
            setNomProcedureSequence("GET_SEQ_ANNULATIONUTILISATEUR");
            setIdAnnulationUser(makePK());
            setRefUser(reference);
            setDaty(Utilitaire.Utilitaire.dateDuJourSql());
            setNomTable("AnnulationUtilisateur");
        }

        public override string getAttributIDName() { return "idAnnulationUser"; }
        public override string getTuppleID() { return getIdAnnulationUser(); }

        public void setIdAnnulationUser(string idAnnulationUser) { this.idAnnulationUser = idAnnulationUser; }
        public string getIdAnnulationUser() { return idAnnulationUser; }

        public void setRefUser(string refUser)
        {
            setRefUser(int.Parse(refUser, System.Globalization.CultureInfo.InvariantCulture));
        }

        public int getRefUser() { return refUser; }
        public void setRefUser(int refUser) { this.refUser = refUser; }

        public void setDaty(DateTime? daty)
        {
            this.daty = daty ?? Utilitaire.Utilitaire.dateDuJourSql();
        }

        public DateTime? getDaty() { return daty; }
    }
}
