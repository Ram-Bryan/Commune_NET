using System;

namespace ApjCore.Historique
{
    /// <summary>Portage de historique.ParamCrypt.</summary>
    public class ParamCrypt : Bean.ClassMAPTable
    {
        public string id { get; set; }
        public int niveau { get; set; }
        public int croissante { get; set; }
        public string idUtilisateur { get; set; }

        public ParamCrypt()
        {
            setNomTable("ParamCrypt");
        }

        public ParamCrypt(string id, int niveau, int croissante, string idUtilisateur)
        {
            this.id = id;
            this.niveau = niveau;
            this.croissante = croissante;
            this.idUtilisateur = idUtilisateur;
            setNomTable("ParamCrypt");
        }

        public ParamCrypt(int niveau, int croissante, string idUtilisateur)
        {
            this.niveau = niveau;
            this.croissante = croissante;
            this.idUtilisateur = idUtilisateur;
            setNomTable("ParamCrypt");
            setIndicePk("CRY");
            setNomProcedureSequence("getseqParamCrypt");
            setId(makePK());
        }

        public override string getAttributIDName() { return "id"; }
        public override string getTuppleID() { return id; }

        public int getCroissante() { return croissante; }
        public void setCroissante(int croissante) { this.croissante = croissante; }

        public string getId() { return id; }
        public void setId(string id) { this.id = id; }

        public string getIdUtilisateur() { return idUtilisateur; }
        public void setIdUtilisateur(string idUtilisateur) { this.idUtilisateur = idUtilisateur; }

        public int getNiveau() { return niveau; }
        public void setNiveau(int niveau) { this.niveau = niveau; }
    }
}
