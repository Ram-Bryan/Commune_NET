namespace ApjCore.Bean
{
    /// <summary>Portage de bean.TypeObjetClasse.</summary>
    public class TypeObjetClasse : ClassMAPTable
    {
        public string val { get; set; }
        public string desce { get; set; }
        public string id { get; set; }
        public string idParent { get; set; }

        public TypeObjetClasse()
        {
        }

        public TypeObjetClasse(string nomTable, string nomProcedure, string suff, string vale, string desc, string idParent)
        {
            setNomTable(nomTable);
            setNomProcedureSequence(nomProcedure);
            setIdParent(idParent);
            setIndicePk(suff);
            id = makePK();
            val = vale;
            setDesce(desc);
        }

        public TypeObjetClasse(string nomTable, string ide, string vale, string desc, string idParent)
        {
            setNomTable(nomTable);
            setId(ide);
            setVal(vale);
            setDesce(desc);
            setIdParent(idParent);
        }

        public TypeObjetClasse(string ide, string vale, string desc, string idParent)
        {
            id = ide;
            val = vale;
            setDesce(desc);
            setIdParent(idParent);
        }

        public override string getAttributIDName() { return "id"; }
        public override string getTuppleID() { return id; }

        public void setVal(string val) { this.val = val; }
        public string getVal() { return val; }

        public void setDesce(string desc) { desce = string.IsNullOrEmpty(desc) ? "-" : desc; }
        public string getDesce() { return desce; }

        public void setId(string id) { this.id = id; }
        public string getId() { return id; }

        public string getIdParent() { return idParent; }
        public void setIdParent(string idParent) { this.idParent = idParent; }
    }
}
