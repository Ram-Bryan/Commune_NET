using System;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.AssociationTable.</summary>
    public class AssociationTable : ClassMAPTable
    {
        public string id { get; set; }
        public string t1 { get; set; }
        public string t2 { get; set; }
        private string tUnion;
        public string vueSituation2 { get; set; }
        public string vueSituation1 { get; set; }

        public AssociationTable()
        {
        }

        public AssociationTable(string id, string t1, string t2, string tUnion, string v1, string v2)
        {
            setNomTable("AssociationTable");
            setId(id);
            setT1(t1);
            setT2(t2);
            setVueSituation1(v1);
            setVueSituation2(v2);
            setTUnion(tUnion);
        }

        public override string getAttributIDName() { return "id"; }
        public override string getTuppleID() { return getId(); }

        public string getId() { return id; }
        public string getT1() { return t1; }
        public string getT2() { return t2; }
        public string getVueSituation1() { return vueSituation1; }
        public string getVueSituation2() { return vueSituation2; }

        public void setId(string id) { this.id = id; }
        public void setT1(string t1) { this.t1 = t1; }
        public void setT2(string t2) { this.t2 = t2; }
        public void setVueSituation1(string vueSituation1) { this.vueSituation1 = vueSituation1; }
        public void setVueSituation2(string vueSituation2) { this.vueSituation2 = vueSituation2; }
        public void setTUnion(string tUnion) { this.tUnion = tUnion; }
        public string getTUnion() { return tUnion; }
    }
}
