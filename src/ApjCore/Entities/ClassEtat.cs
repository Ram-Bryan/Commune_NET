using System;
using System.Data.Common;
using ApjCore.Constante;
using ApjCore.Utilitaire;

namespace ApjCore.Bean
{
    /// <summary>
    /// Portage de bean.ClassEtat.
    /// Les dépendances métier (UserEJB / Utilisateur) sont remplacées par
    /// IUserEjb / ICurrentUser dans les couches supérieures.
    /// </summary>
    public abstract class ClassEtat : ClassUser
    {
        private bool isHierarchique = false;
        private string[] roleValidation = null;

        protected ClassEtat()
        {
            etat = ConstanteEtat.getEtatCreer();
        }

        public int etat { get; set; }

        public bool getIsHierarchique() { return isHierarchique; }
        public void setIsHierarchique(bool hierarchique) { isHierarchique = hierarchique; }

        public string[] getRoleValidation() { return roleValidation; }
        public void setRoleValidation(string[] value) { roleValidation = value; }

        public int getEtat() { return etat; }
        public void setEtat(int etat) { this.etat = etat; }

        public virtual void changeState(string action, string user, DbConnection connection)
        {
        }

        public override int updateObject(string u, DbConnection c)
        {
            if (getEtat() >= ConstanteEtat.getEtatValider())
            {
                throw new Exception("Impossible de modifier un objet deja valide");
            }
            return updateToTableWithHisto(u, c);
        }

        public string getEtatText(int value)
        {
            return chaineEtat(value);
        }

        public virtual string chaineEtat(int value)
        {
            if (value == ConstanteEtat.getEtatCreer())
            {
                return "<b style='color:lightskyblue' multi-lang>CR&Eacute;&Eacute;(E)</b>";
            }
            if (value == ConstanteEtat.getEtatValider())
            {
                return "<b style='color:green' multi-lang>TRAIT&Eacute;(E)</b>";
            }
            if (value == ConstanteEtat.getEtatAnnuler())
            {
                return "<b style='color:orange' multi-lang>ANNUL&Eacute;(E)</b>";
            }
            if (value == ConstanteEtat.getEtatCloture())
            {
                return "<b style='color:orange' multi-lang>CLOTUR&Eacute;(E)</b>";
            }
            if (value == ConstanteEtat.getEtatPlanifie())
            {
                return "<b style='color:lightskyblue' multi-lang>PLANIFI&Eacute;(E)</b>";
            }
            if (value == ConstanteEtat.getEtatInterviewe())
            {
                return "<b style='color:lightskyblue' multi-lang>INTERVIEW&Eacute;(E)</b>";
            }
            return "<b style='color:lightskyblue' multi-lang>AUTRE</b>";
        }

        public virtual string chaineEtat()
        {
            return chaineEtat(getEtat());
        }

        /// <summary>
        /// Portage de annulerVisa(String u, Connection c).
        /// </summary>
        public virtual void annulerVisa(string u, DbConnection c)
        {
            bool ouvert = false;
            try
            {
                if (c == null)
                {
                    c = new UtilDB().GetConn();
                    ouvert = true;
                }
                setMode("modif");
                controlerAnnulationVisa(c);
                setEtat(ConstanteEtat.getEtatCreer());
                updateToTableWithHisto(u, c);
            }
            finally
            {
                if (ouvert && c != null)
                {
                    c.Close();
                }
            }
        }

        public virtual void controleAnnuler(DbConnection c)
        {
            if (getEtat() >= ConstanteEtat.getEtatValider())
            {
                throw new Exception("Impossible à annuler, deja valide");
            }
        }

        public virtual void controleAnnulerVisa(DbConnection c)
        {
            if (getEtat() > ConstanteEtat.getEtatValider())
            {
                throw new Exception("Impossible d annuler le Visa, superieur valide");
            }
        }

        public virtual void controlerAnnulationVisa(DbConnection c)
        {
        }

        public override void controleVisa(DbConnection c)
        {
            if (getEtat() > ConstanteEtat.getEtatValider())
            {
                throw new Exception("Impossible d annuler le Visa, superieur valide");
            }
        }

        public virtual ClassMAPTable validerObject(string user, DbConnection connection)
        {
            setMode("modif");
            controlerUpdate(connection);
            if (etat > 0 && etat < ConstanteEtat.getEtatValider() && !getIsHierarchique() && getRoleValidation() == null)
                setEtat(ConstanteEtat.getEtatValider());
            setActionValidation("Validation");
            updateToTableWithHisto(user, connection);
            return this;
        }

        public virtual ClassMAPTable cloturerObject(string user, DbConnection connection)
        {
            setMode("modif");
            setEtat(ConstanteEtat.getEtatCloture());
            controler(connection);
            updateToTableWithHisto(user, connection);
            return this;
        }

        public virtual ClassMAPTable payerObject(string user, DbConnection connection)
        {
            setMode("modif");
            setEtat(19);
            controler(connection);
            updateToTableWithHisto(user, connection);
            return this;
        }

        public virtual int annulerObject(string user, DbConnection connection)
        {
            controleAnnuler(connection);
            setMode("modif");
            setEtat(ConstanteEtat.getEtatAnnuler());
            return updateToTableWithHisto(user, connection);
        }

        public virtual ClassMAPTable finaliserObject(string user, DbConnection connection)
        {
            setMode("modif");
            setEtat(ConstanteEtat.getConstanteEtatFinaliser());
            controler(connection);
            updateToTableWithHisto(user, connection);
            return this;
        }
    }
}
