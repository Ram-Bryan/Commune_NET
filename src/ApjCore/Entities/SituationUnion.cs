namespace ApjCore.Bean
{
    /// <summary>Portage de bean.SituationUnion.</summary>
    public class SituationUnion : ClassMAPTable
    {
        private string id;
        private double montant;
        private double montantMap;
        private int nombreMap;

        public override string getAttributIDName() { return "id"; }
        public override string getTuppleID() { return id; }

        public void setId(string id) { this.id = id; }
        public string getId() { return id; }

        public void setMontant(double montant) { this.montant = montant; }
        public double getMontant() { return montant; }

        public void setMontantMap(double montantMap) { this.montantMap = montantMap; }
        public double getMontantMap() { return montantMap; }

        public void setNombreMap(int nombreMap) { this.nombreMap = nombreMap; }
        public int getNombreMap() { return nombreMap; }
    }
}
