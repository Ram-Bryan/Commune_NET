using System;
using System.Data.Common;
using ApjCore.Abstractions;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.AnalyseLien.</summary>
    public class AnalyseLien : ClassMAPTable
    {
        private string id;
        private string page;
        private int idUtilisateur;
        private string titre;
        private string lien;

        public AnalyseLien()
        {
            setNomTable("analyselien");
        }

        public string getId() { return id; }
        public void setId(string id) { this.id = id; }

        public string getPage() { return page; }
        public void setPage(string page) { this.page = page; }

        public int getIdUtilisateur() { return idUtilisateur; }
        public void setIdUtilisateur(int idUtilisateur) { this.idUtilisateur = idUtilisateur; }

        public string getTitre() { return titre; }
        public void setTitre(string titre)
        {
            if (getMode() == "modif" && string.IsNullOrEmpty(titre))
            {
                throw new Exception("Titre ne peut etre null");
            }
            this.titre = titre;
        }

        public void controler(ICurrentUser user)
        {
            if (user == null || idUtilisateur.ToString(System.Globalization.CultureInfo.InvariantCulture) != user.GetTuppleID())
            {
                throw new Exception("Utilisateur non valide");
            }
        }

        public string getLien() { return lien; }
        public void setLien(string lien) { this.lien = lien; }

        public override string getTuppleID() { return getId(); }
        public override string getAttributIDName() { return "id"; }

        public override void construirePK(DbConnection c)
        {
            preparePk("AL", "getseqanalyselien");
            setId(makePK(c));
        }
    }
}
