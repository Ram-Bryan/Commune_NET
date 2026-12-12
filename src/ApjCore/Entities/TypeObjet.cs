using System;
using System.Data.Common;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.TypeObjet.</summary>
    public class TypeObjet : ClassMAPTable
    {
        public string val { get; set; }
        public string desce { get; set; }
        public string id { get; set; }

        public static TypeObjet[] filtrer(string id, string val, string desce, TypeObjet[] parametre)
        {
            string[] col = new string[] { "id", "val", "desce" };
            string[] valeur = new string[] { id, val, desce };
            return (TypeObjet[])AdminGen.find(parametre, col, valeur);
        }

        public static TypeObjet getById(string id, TypeObjet[] parametre)
        {
            string[] col = new string[] { "id" };
            string[] valeur = new string[] { id };
            TypeObjet[] retour = (TypeObjet[])AdminGen.find(parametre, col, valeur);
            if (retour != null)
            {
                return retour[0];
            }
            return null;
        }

        public TypeObjet(string nomTable, string nomProcedure, string suff, string vale, string desc)
        {
            setNomTable(nomTable);
            setNomProcedureSequence(nomProcedure);
            setIndicePk(suff);
            id = makePK();
            val = vale;
            setDesce(desc);
        }

        public TypeObjet(string nomTable, string ide, string vale, string desc)
        {
            setNomTable(nomTable);
            id = ide;
            val = vale;
            setDesce(desc);
        }

        public TypeObjet(string ide, string vale, string desc)
        {
            id = ide;
            val = vale;
            setDesce(desc);
        }

        public TypeObjet(string nt)
        {
            setNomTable(nt);
        }

        public TypeObjet()
        {
        }

        public override string getAttributIDName() { return "id"; }
        public override string getTuppleID() { return id; }

        public void setVal(string val) { this.val = val; }
        public string getVal() { return val; }

        public void setDesce(string desc) { desce = desc == null ? "-" : desc; }
        public string getDesce() { return desce; }

        public void setId(string id) { this.id = id; }
        public string getId() { return id; }

        public override string getValColLibelle() { return val; }

        public static TypeObjet[] get(string nom_Table)
        {
            try
            {
                TypeObjet to = new TypeObjet();
                to.setNomTable(nom_Table);
                return (TypeObjet[])CGenUtil.rechercher(to, null, null, "");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return null;
            }
        }

        public override string[] getMotCles() { return new string[] { "id", "val", "desce" }; }
        public override string[] getValMotCles() { return new string[] { "id", "val", "desce" }; }
    }
}
