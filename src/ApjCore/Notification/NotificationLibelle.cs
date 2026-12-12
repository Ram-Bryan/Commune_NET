using System;
using ApjCore.Bean;

namespace ApjCore.Notification
{
    /// <summary>Portage de notification.NotificationLibelle.</summary>
    public class NotificationLibelle : ClassEtat
    {
        private string id;
        private string objet;
        private string message;
        private string iduser;
        private string direction;
        private string service;
        private string destinataire;
        private string idobjet;
        private string lien;
        private string iduser_recevant;
        private string prestation;
        private string heure;
        private DateTime? daty;
        private int priorite;
        private int classee;

        public NotificationLibelle()
        {
            setNomTable("NOTIFICATION");
        }

        public override string getTuppleID() { return id; }
        public override string getAttributIDName() { return "id"; }

        public string getId() { return id; }
        public void setId(string id) { this.id = id; }

        public string getObjet() { return objet; }
        public void setObjet(string objet) { this.objet = objet; }

        public string getMessage() { return message; }
        public void setMessage(string message) { this.message = message; }

        public string getPrestation() { return prestation; }
        public void setPrestation(string prestation) { this.prestation = prestation; }

        public string getIdobjet() { return idobjet; }
        public void setIdobjet(string idobjet) { this.idobjet = idobjet; }

        public string getIduser() { return iduser; }
        public void setIduser(string iduser) { this.iduser = iduser; }

        public string getService() { return service; }
        public void setService(string service) { this.service = service; }

        public string getDirection() { return direction; }
        public void setDirection(string direction) { this.direction = direction; }

        public int getPriorite() { return priorite; }
        public void setPriorite(int priorite) { this.priorite = priorite; }

        public int getClassee() { return classee; }
        public void setClassee(int classee) { this.classee = classee; }

        public string getLien() { return lien; }
        public void setLien(string lien) { this.lien = lien; }

        public DateTime? getDaty() { return daty; }
        public void setDaty(DateTime? daty) { this.daty = daty; }

        public string getIduser_recevant() { return iduser_recevant; }
        public void setIduser_recevant(string iduser_recevant) { this.iduser_recevant = iduser_recevant; }

        public string getDestinataire() { return destinataire; }
        public void setDestinataire(string destinataire) { this.destinataire = destinataire; }

        public string getHeure() { return heure; }
        public void setHeure(string heure) { this.heure = heure; }
    }
}
