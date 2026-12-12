using System;
using System.Data.Common;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.RejetTable.</summary>
    public class RejetTable : ClassMAPTable
    {
        private string id;
        private DateTime? daty;
        private string remarque;
        private string mere;
        private string motif;
        private string categorierejet;

        public RejetTable()
        {
        }

        public RejetTable(string id, DateTime? daty, string remarque, string mere, string motif, string categorierejet)
        {
            this.id = id;
            this.daty = daty;
            this.remarque = remarque;
            this.mere = mere;
            this.motif = motif;
            this.categorierejet = categorierejet;
        }

        public RejetTable(DateTime? daty, string remarque, string mere, string motif, string categorierejet)
        {
            this.daty = daty;
            this.remarque = remarque;
            this.mere = mere;
            this.motif = motif;
            this.categorierejet = categorierejet;
        }

        public override void construirePK(DbConnection c)
        {
            preparePk("REJ", "getSeqRejet");
            setId(makePK(c));
        }

        public override string getAttributIDName() { return "id"; }
        public override string getTuppleID() { return getId(); }

        public string getId() { return id; }
        public void setId(string id) { this.id = id; }

        public DateTime? getDaty() { return daty; }
        public void setDaty(DateTime? daty) { this.daty = daty; }

        public string getRemarque() { return remarque; }
        public void setRemarque(string remarque) { this.remarque = remarque; }

        public string getMere() { return mere; }
        public void setMere(string mere) { this.mere = mere; }

        public string getMotif() { return motif; }
        public void setMotif(string motif) { this.motif = motif; }

        public string getCategorierejet() { return categorierejet; }
        public void setCategorierejet(string categorierejet) { this.categorierejet = categorierejet; }
    }
}
