using System;
using System.Data.Common;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.UploadPj.</summary>
    public class UploadPj : ClassMAPTable
    {
        public string id { get; set; }
        public string libelle { get; set; }
        public string chemin { get; set; }
        public string mere { get; set; }

        public UploadPj(string nomTable, string nomProcedure, string suff, string libelle, string chemin, string mere)
        {
            setNomTable(nomTable);
            setNomProcedureSequence(nomProcedure);
            setIndicePk(suff);
            setLibelle(libelle);
            setChemin(chemin);
            setMere(mere);
        }

        public UploadPj(string nt)
        {
            setNomTable(nt);
        }

        public UploadPj()
        {
        }

        public override void construirePK(DbConnection c)
        {
            preparePk(getINDICE_PK(), getNomProcedureSequence());
            setId(makePK(c));
        }

        public override string getAttributIDName() { return "id"; }
        public override string getTuppleID() { return id; }

        public string getChemin() { return chemin; }
        public void setChemin(string chemin) { this.chemin = chemin; }

        public string getMere() { return mere; }
        public void setMere(string mere) { this.mere = mere; }

        public void setLibelle(string libelle) { this.libelle = libelle == null ? "-" : libelle; }
        public string getLibelle() { return libelle; }

        public void setId(string id) { this.id = id; }
        public string getId() { return id; }
    }
}
