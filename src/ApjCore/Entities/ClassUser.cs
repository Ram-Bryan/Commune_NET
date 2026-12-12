using System;

namespace ApjCore.Bean
{
    /// <summary>
    /// Portage de bean.ClassUser.
    /// Les champs Java sont exposés en propriétés C# (réflexion du framework)
    /// tout en conservant les accesseurs Java getXxx/setXxx.
    /// </summary>
    public abstract class ClassUser : ClassMAPTable
    {
        public string iduser { get; set; }
        public string idverif { get; set; }
        public string idrempli { get; set; }
        public DateTime? dateverif { get; set; }
        public DateTime? daterempli { get; set; }
        public DateTime? datesaisie { get; set; }
        public string direction { get; set; }
        public string service { get; set; }

        public string getDirection() { return direction; }
        public void setDirection(string direction) { this.direction = direction; }

        public DateTime? getDatesaisie() { return datesaisie; }
        public void setDatesaisie(DateTime? datesaisie) { this.datesaisie = datesaisie; }

        public string getService() { return service; }
        public void setService(string service) { this.service = service; }

        public string getIduser() { return iduser; }
        public void setIduser(string iduser) { this.iduser = iduser; }

        public string getIdverif() { return idverif; }
        public void setIdverif(string idverif) { this.idverif = idverif; }

        public string getIdrempli() { return idrempli; }
        public void setIdrempli(string idrempli) { this.idrempli = idrempli; }

        public DateTime? getDateverif() { return dateverif; }
        public void setDateverif(DateTime? dateverification) { this.dateverif = dateverification; }

        public DateTime? getDaterempli() { return daterempli; }
        public void setDaterempli(DateTime? dateremplissage) { this.daterempli = dateremplissage; }
    }
}
