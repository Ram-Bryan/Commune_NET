using ApjCore.Bean;

namespace ApjCore.Configuration
{
    /// <summary>Portage de config.ClasseEtFiche.</summary>
    public class ClasseEtFiche : ClassMAPTable
    {
        internal string id;
        internal string classe;
        internal string fiche;
        internal string libelle;

        public string getId() { return id; }
        public void setId(string id) { this.id = id; }

        public string getClasse() { return classe; }
        public void setClasse(string classe) { this.classe = classe; }

        public string getFiche() { return fiche; }
        public void setFiche(string fiche) { this.fiche = fiche; }

        public string getLibelle() { return libelle; }
        public void setLibelle(string libelle) { this.libelle = libelle; }

        public override string getTuppleID() { return id; }
        public override string getAttributIDName() { return "id"; }
    }
}
