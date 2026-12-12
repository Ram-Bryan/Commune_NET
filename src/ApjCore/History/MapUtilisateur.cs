using System;
using System.Data.Common;
using ApjCore.Abstractions;

namespace ApjCore.Historique
{
    /// <summary>Portage de historique.MapUtilisateur.</summary>
    public class MapUtilisateur : Bean.ClassMAPTable, ICurrentUser
    {
        public string loginuser { get; set; }
        public string pwduser { get; set; }
        public string idrole { get; set; }
        public string nomuser { get; set; }
        public string adruser { get; set; }
        public string teluser { get; set; }
        public int refuser { get; set; }
        public int rang { get; set; }
        internal MapRoles role;

        public void setRole(MapRoles role) { this.role = role; }

        public int getRang() { return rang; }
        public void setRang(int rang) { this.rang = rang; }

        public MapUtilisateur()
        {
            setNomTable("utilisateur");
        }

        public MapUtilisateur(int refus, string loginus, string pwdus, string nomus, string adrus, string telus, string idrol)
        {
            setRefuser(refus);
            setLoginuser(loginus);
            setPwduser(pwdus);
            setNomuser(nomus);
            setAdruser(adrus);
            setTeluser(telus);
            setIdrole(idrol);
            setNomTable("utilisateur");
        }

        public MapUtilisateur(string refus, string loginus, string pwdus, string nomus, string adrus, string telus, string idrol)
        {
            setRefuser(Utilitaire.Utilitaire.stringToInt(refus));
            setLoginuser(loginus);
            setPwduser(pwdus);
            setNomuser(nomus);
            setAdruser(adrus);
            setTeluser(telus);
            setIdrole(idrol);
            setNomTable("utilisateur");
        }

        public MapUtilisateur(string loginus, string pwdus, string nomus, string adrus, string telus, string idrol)
        {
            setNomTable("utilisateur");
            setRefuser(Utilitaire.Utilitaire.getMaxSeq("getsequtilisateur"));
            setLoginuser(loginus);
            setPwduser(pwdus);
            setNomuser(nomus);
            setAdruser(adrus);
            setTeluser(telus);
            setIdrole(idrol);
            setNomTable("utilisateur");
        }

        public MapUtilisateur(string loginuser, string pwduser)
        {
            this.loginuser = loginuser;
            this.pwduser = pwduser;
            setNomTable("utilisateur");
            setNombreChamp(7);
        }

        public override string getAttributIDName() { return "refuser"; }
        public override string getTuppleID() { return refuser.ToString(System.Globalization.CultureInfo.InvariantCulture); }

        public MapRoles getRole() { return role; }

        public string getEtat()
        {
            // Le mécanisme Java s'appuie sur AnnulationUtilisateurUtil (domaine).
            // Le socle .NET laisse l'état activé par défaut ; la couche métier
            // peut surcharger ou interroger la table dédiée.
            return "activer";
        }

        public bool isSuperUser()
        {
            return "dg".Equals(idrole, StringComparison.OrdinalIgnoreCase)
                   || "controle".Equals(idrole, StringComparison.OrdinalIgnoreCase);
        }

        public string getLoginuser() { return loginuser; }
        public void setLoginuser(string loginuser) { this.loginuser = loginuser; }

        public string getPwduser() { return pwduser; }
        public void setPwduser(string pwduser)
        {
            if (getMode() == "modif" && string.IsNullOrEmpty(pwduser))
            {
                throw new Exception("Mots de passe invalide");
            }
            this.pwduser = pwduser;
        }

        public string getIdrole() { return idrole; }
        public void setIdrole(string idrole) { this.idrole = idrole; }

        public string getNomuser() { return nomuser; }
        public void setNomuser(string nomuser) { this.nomuser = nomuser; }

        public string getAdruser() { return adruser; }
        public void setAdruser(string adruser) { this.adruser = adruser; }

        public string getTeluser() { return teluser; }
        public void setTeluser(string teluser) { this.teluser = teluser; }

        public int getRefuser() { return refuser; }
        public void setRefuser(int refuser) { this.refuser = refuser; }
        public void setRefuser(string refuser) { this.refuser = Utilitaire.Utilitaire.stringToInt(refuser); }

        public override string[] getMotCles() { return new string[] { "refuser", "loginuser" }; }

        // ICurrentUser
        string ICurrentUser.GetTuppleID() { return getTuppleID(); }
        string ICurrentUser.GetLoginuser() { return loginuser; }
        string ICurrentUser.GetIdrole() { return idrole; }
        int ICurrentUser.GetRang() { return rang; }
        string ICurrentUser.GetNomuser() { return nomuser; }
        string ICurrentUser.GetAdruser() { return adruser; }
        bool ICurrentUser.IsSuperUser() { return isSuperUser(); }
    }
}
