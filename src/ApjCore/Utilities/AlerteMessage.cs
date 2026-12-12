using System;

namespace ApjCore.Utilitaire
{
    /// <summary>Portage de utilitaire.AlerteMessage.</summary>
    public class AlerteMessage
    {
        private string id;
        private DateTime? daty;
        private string message;
        private string objet;
        private string lieu;
        private string remarque;
        private int etat;

        public string getId() { return id; }
        public void setId(string id) { this.id = id; }

        public DateTime? getDaty() { return daty; }
        public void setDaty(DateTime? daty) { this.daty = daty; }

        public string getMessage() { return message; }
        public void setMessage(string message) { this.message = message; }

        public string getObjet() { return objet; }
        public void setObjet(string objet) { this.objet = objet; }

        public string getLieu() { return lieu; }
        public void setLieu(string lieu) { this.lieu = lieu; }

        public string getRemarque() { return remarque; }
        public void setRemarque(string remarque) { this.remarque = remarque; }

        public int getEtat() { return etat; }
        public void setEtat(int etat) { this.etat = etat; }
    }
}
