using System;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.RgMultiple.</summary>
    public class RgMultiple : ClassMAPTable
    {
        private string[] colonneGroupe;
        private double[] sommeGroupe;
        private int nombre;

        public RgMultiple()
        {
        }

        public RgMultiple(string[] col, double[] s, int nb)
        {
            setColonneGroupe(col);
            setSommeGroupe(s);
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

        public void setColonneGroupe(string[] colonneGroupe) { this.colonneGroupe = colonneGroupe; }
        public string[] getColonneGroupe() { return colonneGroupe; }

        public void setSommeGroupe(double[] sommeGroupe) { this.sommeGroupe = sommeGroupe; }
        public double[] getSommeGroupe() { return sommeGroupe; }

        public void setNombre(int nombre) { this.nombre = nombre; }
        public int getNombre() { return nombre; }
    }
}
