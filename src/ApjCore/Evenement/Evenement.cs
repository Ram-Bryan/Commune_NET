using System;
using System.Data.Common;
using ApjCore.Bean;

namespace ApjCore.Evenement
{
    /// <summary>Portage de evenement.Evenement.</summary>
    public class Evenement : ClassMAPTable
    {
        private string id;
        private string titre;
        private DateTime? daty;
        private string heure;
        private double startHour;
        private string id_Theme;
        private string description;

        public Evenement()
        {
            setNomTable("EVENEMENT_CALENDRIER");
        }

        public string getId() { return id; }
        public void setId(string id) { this.id = id; }

        public string getTitre() { return titre; }
        public void setTitre(string titre) { this.titre = titre; }

        public DateTime? getDaty() { return daty; }
        public void setDaty(DateTime? daty) { this.daty = daty; }

        public string getHeure() { return heure; }
        public void setHeure(string heure) { this.heure = heure; }

        public double getStartHour() { return startHour; }
        public void setStartHour(double start_Hour)
        {
            // Fidélité au code Java d'origine (auto-affectation).
            this.startHour = this.startHour;
        }

        public string getId_Theme() { return id_Theme; }
        public void setId_Theme(string id_Theme) { this.id_Theme = id_Theme; }

        public string getDescription() { return description; }
        public void setDescription(string description) { this.description = description; }

        public override void construirePK(DbConnection c)
        {
            preparePk("EVT", "getseqEVENEMENT_CALENDRIER");
            setId(makePK(c));
        }

        public override string getTuppleID() { return id; }
        public override string getAttributIDName() { return "id"; }
    }
}
