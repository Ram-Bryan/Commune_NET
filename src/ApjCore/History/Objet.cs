using System;

namespace ApjCore.Historique
{
    /// <summary>Portage de historique.Objet.</summary>
    public class Objet : Bean.ClassMAPTable
    {
        public string objet { get; set; }
        public string desce { get; set; }

        public Objet(string objete, string desc)
        {
            if (string.IsNullOrEmpty(objete))
            {
                setObjet("-");
            }
            else
            {
                setObjet(objete);
            }
            if (string.IsNullOrEmpty(desc))
            {
                setDesc("-");
            }
            else
            {
                setDesc(desc);
            }
        }

        public override string getAttributIDName() { return "objet"; }
        public override string getTuppleID() { return objet; }

        public void setObjet(string objet) { this.objet = objet; }
        public string getObjet() { return objet; }

        public void setDesc(string desc) { this.desce = string.IsNullOrEmpty(desc) ? "-" : desc; }
        public string getDesc() { return desce; }
    }
}
