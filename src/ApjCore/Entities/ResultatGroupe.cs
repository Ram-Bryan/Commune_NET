using System;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.ResultatGroupe.</summary>
    public class ResultatGroupe : ClassMAPTable
    {
        private string nomColonne;
        private double somme;
        private double nombre;

        public ResultatGroupe()
        {
        }

        public ResultatGroupe(string nomCol, double som, double nb)
        {
            setNomColonne(nomCol);
            setSomme(som);
            setNombre(nb);
        }

        public override string getAttributIDName()
        {
            throw new NotSupportedException("Méthode getAttributIDName() non implémentée.");
        }

        public override string getTuppleID()
        {
            throw new NotSupportedException("Méthode getTuppleID() non implémentée.");
        }

        public void setNomColonne(string nomColonne) { this.nomColonne = nomColonne; }
        public string getNomColonne() { return nomColonne; }

        public void setSomme(double somme) { this.somme = somme; }
        public double getSomme() { return somme; }

        public void setNombre(double nombre) { this.nombre = nombre; }
        public double getNombre() { return nombre; }
    }
}
