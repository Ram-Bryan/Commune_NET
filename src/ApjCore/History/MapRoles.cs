using System;

namespace ApjCore.Historique
{
    /// <summary>Portage de historique.MapRoles.</summary>
    public class MapRoles : Bean.ClassMAPTable
    {
        public string idrole { get; set; }
        public string descrole { get; set; }
        public int rang { get; set; }

        public MapRoles()
        {
            setNomTable("roles");
        }

        public MapRoles(string descRole, string idRole)
        {
            descrole = descRole;
            idrole = idRole;
            setNomTable("roles");
        }

        public MapRoles(string descRole, string idRole, int rang)
        {
            descrole = descRole;
            idrole = idRole;
            setRang(rang);
            setNomTable("roles");
        }

        public override string getAttributIDName() { return "idrole"; }
        public override string getTuppleID() { return idrole; }

        public int getRang() { return rang; }
        public void setRang(int rang) { this.rang = rang; }

        public string getDescrole() { return descrole; }
        public void setDescrole(string descrole) { this.descrole = descrole; }

        public void setIdrole(string idrole) { this.idrole = idrole; }
        public string getIdrole() { return idrole; }
    }
}
