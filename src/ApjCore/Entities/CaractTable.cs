using System;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.CaractTable.</summary>
    public class CaractTable : ClassMAPTable
    {
        public string id { get; set; }
        public string nomSeq { get; set; }
        public string nomProc { get; set; }
        public string nomFille { get; set; }

        // Le champ nomTable est déjà porté par ClassMAPTable ; on garde ici un
        // stockage local pour respecter la surcharge Java.
        private string tableName;

        public CaractTable()
        {
        }

        public CaractTable(string i, string nomT, string nomS, string nomProc)
        {
            id = i;
            tableName = nomT;
            nomSeq = nomS;
            this.nomProc = nomProc;
        }

        public override string getAttributIDName() { return "id"; }
        public override string getTuppleID() { return id; }

        public void setId(string id) { this.id = id; }
        public string getId() { return id; }

        public override void setNomTable(string nomTable) { tableName = nomTable; }
        public override string getNomTable() { return tableName; }

        public void setNomSeq(string nomSeq) { this.nomSeq = nomSeq; }
        public string getNomSeq() { return nomSeq; }

        public void setNomProc(string nomProc) { this.nomProc = nomProc; }
        public string getNomProc() { return nomProc; }

        public void setNomFille(string nomFille) { this.nomFille = nomFille; }
        public string getNomFille() { return nomFille; }
    }
}
