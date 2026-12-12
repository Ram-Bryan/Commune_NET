using System;
using ApjCore.Bean;

namespace ApjCore.Historique
{
    /// <summary>Portage de historique.HistoriqueEtat.</summary>
    public class HistoriqueEtat : ClassMAPTable
    {
        public string id { get; set; }
        public string idMere { get; set; }
        public string idUser { get; set; }
        public string idEtat { get; set; }
        public DateTime? dateModification { get; set; }

        public HistoriqueEtat(string i, string mere, string user, string idEta, DateTime? dateModif)
        {
            setNomTable("historiqueetat");
            setId(i);
            setIdMere(mere);
            setIdUser(user);
            setIdEtat(idEta);
            setDateModification(dateModif);
        }

        public HistoriqueEtat(string mere, string user, string idEta, DateTime? dateModif)
        {
            setNomTable("historiqueetat");
            setIndicePk("HE");
            setNomProcedureSequence("getSeqHistoriqueEtat");
            setId(makePK());
            setIdMere(mere);
            setIdUser(user);
            setIdEtat(idEta);
            setDateModification(dateModif);
        }

        public HistoriqueEtat(string mere, string user, string idEta, string dateModif)
        {
            setNomTable("historiqueetat");
            setIndicePk("HE");
            setNomProcedureSequence("getSeqHistoriqueEtat");
            setId(makePK());
            setIdMere(string.IsNullOrEmpty(mere) ? "-" : mere);
            setIdUser(string.IsNullOrEmpty(user) ? "-" : user);
            setIdEtat(string.IsNullOrEmpty(idEta) ? "-" : idEta);
            if (string.IsNullOrEmpty(dateModif))
            {
                setDateModification(Utilitaire.Utilitaire.dateDuJourSql());
            }
            else
            {
                setDateModification(Utilitaire.Utilitaire.string_date("dd/MM/yyyy", dateModif));
            }
        }

        public override string getAttributIDName() { return "id"; }
        public override string getTuppleID() { return id; }

        public void setId(string id) { this.id = id; }
        public string getId() { return id; }

        public void setIdMere(string idMere) { this.idMere = idMere; }
        public string getIdMere() { return idMere; }

        public void setIdUser(string idUser) { this.idUser = idUser; }
        public string getIdUser() { return idUser; }

        public void setIdEtat(string idEtat) { this.idEtat = idEtat; }
        public string getIdEtat() { return idEtat; }

        public void setDateModification(DateTime? dateModification) { this.dateModification = dateModification; }
        public DateTime? getDateModification() { return dateModification; }
    }
}
