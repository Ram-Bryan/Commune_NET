using System;
using System.Data.Common;
using System.Reflection;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.Process.</summary>
    public class Process : ClassMAPTable
    {
        internal string acteur;
        private string idHistorique;
        private DateTime? dateHistorique;
        private string heure;
        private string objet;
        private string action;
        internal double dureeTravux = 0.0;
        internal double dureeBlocage = 0.0;
        internal double ecart;
        private string idUtilisateur;
        private string refObjet;
        internal string remarque;

        public Process()
        {
            setNomTable("Process");
            setNomProcedureSequence("getSeqProcess");
            setINDICE_PK("PRO");
        }

        public double getEcart() { return ecart; }
        public void setEcart(double ecart) { this.ecart = ecart; }

        public double getDureeTravux() { return dureeTravux; }
        public void setDureeTravux(double dureeTravux) { this.dureeTravux = dureeTravux; }

        public double getDureeBlocage() { return dureeBlocage; }
        public void setDureeBlocage(double dureeBlocage) { this.dureeBlocage = dureeBlocage; }

        public string getIdHistorique() { return idHistorique; }
        public void setIdHistorique(string idHistorique) { this.idHistorique = idHistorique; }

        public DateTime? getDateHistorique() { return dateHistorique; }
        public void setDateHistorique(DateTime? dateHistorique) { this.dateHistorique = dateHistorique; }

        public string getHeure() { return heure; }
        public void setHeure(string heure) { this.heure = heure; }

        public string getObjet() { return objet; }
        public void setObjet(string objet) { this.objet = objet; }

        public string getAction() { return action; }
        public void setAction(string action) { this.action = action; }

        public string getIdUtilisateur() { return idUtilisateur; }
        public void setIdUtilisateur(string idUtilisateur) { this.idUtilisateur = idUtilisateur; }

        public string getRefObjet() { return refObjet; }
        public void setRefObjet(string refObjet) { this.refObjet = refObjet; }

        public string getRemarque() { return remarque; }
        public void setRemarque(string remarque) { this.remarque = remarque; }

        public string getActeur() { return acteur; }
        public void setActeur(string acteur) { this.acteur = acteur; }

        public override string getTuppleID() { return idHistorique; }
        public override string getAttributIDName() { return "idHistorique"; }

        private static Type resolveType(string nom)
        {
            Type t = Type.GetType(nom);
            if (t != null)
            {
                return t;
            }
            foreach (Assembly asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                t = asm.GetType(nom);
                if (t != null)
                {
                    return t;
                }
            }
            return null;
        }

        public override ClassMAPTable createObject(string u, DbConnection c)
        {
            bool isOuvert = false;
            ClassMAPTable cmt = null;
            try
            {
                if (c == null)
                {
                    c = new ApjCore.Utilitaire.UtilDB().GetConn();
                    isOuvert = true;
                }

                Type crtType = resolveType(getObjet());
                ClassMAPTable crt = (ClassMAPTable)Activator.CreateInstance(crtType);
                ClassMAPTable objet = crt.getById(getRefObjet(), null, c);
                if (objet != null)
                {
                    CGenUtil.getMethodDynamiqueAvecConn(objet, u, getAction() + "Object", c);
                }

                if (string.Equals(getAction(), "bloquer", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(getAction(), "terminer", StringComparison.OrdinalIgnoreCase))
                {
                    Process p = new Process();
                    p.setRefObjet(getRefObjet());
                    Process[] proc = (Process[])CGenUtil.rechercher(p, null, null, c,
                        " order by DATEHISTORIQUE desc, heure desc, IDHISTORIQUE desc");
                    if (proc != null && proc.Length > 0)
                    {
                        double ecartValue = ApjCore.Utilitaire.Utilitaire.differenceEnMinutes(
                            proc[0].getDateHistorique(), proc[0].getHeure(),
                            getDateHistorique(), getHeure()) * 60.0;
                        setEcart(ecartValue);
                    }
                }

                cmt = base.createObject(u, c);
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e.Message);
                // .NET : le rollback est porté par une DbTransaction explicite ;
                // sans transaction ambiante, il n'y a rien à annuler.
                throw new Exception("Erreur lors de la creation du process");
            }
            finally
            {
                if (isOuvert && c != null)
                {
                    c.Close();
                }
            }
            return cmt;
        }

        public double getHeureTravaux()
        {
            Process p = new Process();
            p.setRefObjet(getRefObjet());
            Process[] proc = (Process[])CGenUtil.rechercher(p, null, null, "");
            double valeur = 0.0;
            for (int i = 0; i < proc.Length; i++)
            {
                valeur += proc[i].getEcart();
            }
            return valeur / 3600.0;
        }
    }
}
