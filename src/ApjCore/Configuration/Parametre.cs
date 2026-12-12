using ApjCore.Bean;

namespace ApjCore.Configuration
{
    /// <summary>Portage de configuration.Parametre.</summary>
    public class Parametre : ClassMAPTable
    {
        private string id;
        private string idrole;
        private double valeurpourc;

        public Parametre()
        {
            setNomTable("parametre");
        }

        public Parametre(string id, string idrole, double valeurpourc)
        {
            setNomTable("parametre");
            setId(id);
            setIdrole(idrole);
            setValeurpourc(valeurpourc);
        }

        public string getId() { return id; }
        public void setId(string id) { this.id = id; }

        public string getIdrole() { return idrole; }
        public void setIdrole(string idrole) { this.idrole = idrole; }

        public double getValeurpourc() { return valeurpourc; }
        public void setValeurpourc(double valeurpourc) { this.valeurpourc = valeurpourc; }

        public override string getAttributIDName() { return "id"; }
        public override string getTuppleID() { return id; }
    }
}
