using System;
using System.Collections.Generic;
using System.Data.Common;
using ApjCore.Utilitaire;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.ClassFille : entité fille rattachée à une mère par 'mere'.</summary>
    public abstract class ClassFille : ClassEtat
    {
        private ClassMere mere;
        protected string idfille;
        private string liaisonMere;
        private string nomClasseMere;

        public ClassFille()
        {
            setNombreChamp(10);
        }

        public virtual string getNomTableMere() { return null; }

        public ClassMere getMere() { return mere; }
        public void setMere(ClassMere mere)
        {
            this.mere = mere;
            if (mere != null)
            {
                setValChamp(LiaisonMere, mere.getTuppleID());
            }
        }

        public void setMere(string idmere)
        {
            setValChamp(LiaisonMere, idmere);
        }

        public string getIdfille() { return idfille; }
        public void setIdfille(string idfille) { this.idfille = idfille; }

        public string LiaisonMere
        {
            get { return string.IsNullOrEmpty(liaisonMere) ? "mere" : liaisonMere; }
            set { liaisonMere = value; }
        }

        public string getLiaisonMere() { return LiaisonMere; }
        public void setLiaisonMere(string value) { LiaisonMere = value; }

        public string getNomClasseMere() { return nomClasseMere; }
        public void setNomClasseMere(string nomClasseMer) { nomClasseMere = nomClasseMer; }

        public virtual void findMere(string nomTable, DbConnection c)
        {
            if (string.IsNullOrEmpty(nomTable))
            {
                return;
            }
            try
            {
                object mereValue = CGenUtil.getValeurFieldByMethod(this, "mere");
                if (mereValue == null)
                {
                    return;
                }
                ClassMere modele = (ClassMere)Activator.CreateInstance(getTypeMere());
                modele.setNomTable(nomTable);
                CGenUtil.setValChamp(modele, modele.getFieldByName(modele.getAttributIDName()), mereValue.ToString());
                object[] res = CGenUtil.rechercher(modele, null, null, c, "");
                if (res.Length > 0)
                {
                    mere = (ClassMere)res[0];
                }
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e.Message);
            }
        }

        protected virtual Type getTypeMere()
        {
            if (!string.IsNullOrEmpty(nomClasseMere))
            {
                Type type = Type.GetType(nomClasseMere, false);
                if (type != null && typeof(ClassMere).IsAssignableFrom(type)) return type;
                foreach (System.Reflection.Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
                {
                    type = assembly.GetType(nomClasseMere, false);
                    if (type != null && typeof(ClassMere).IsAssignableFrom(type)) return type;
                }
            }
            return typeof(ClassMereImplementation);
        }

        public Champ[] getChamps()
        {
            List<Champ> result = new List<Champ>();
            Champ[] propres = ListeColonneTable.getFromListe(this, null);
            if (propres != null)
            {
                result.AddRange(propres);
            }
            return result.ToArray();
        }

        public override ClassMAPTable[] createObject(DbConnection c)
        {
            try
            {
                if (mere != null)
                {
                    setValChamp("mere", mere.getTuppleID());
                }
                return base.createObject(c);
            }
            catch (Exception e)
            {
                throw new Exception("Erreur création objet fils : " + e.Message, e);
            }
        }

        public override ClassMAPTable[] createObjectBatch(DbConnection c)
        {
            try
            {
                if (mere != null)
                {
                    setValChamp("mere", mere.getTuppleID());
                }
                return base.createObjectBatch(c);
            }
            catch (Exception e)
            {
                throw new Exception("Erreur création objet fils (batch) : " + e.Message, e);
            }
        }

        public override ClassMAPTable createObject(string u, DbConnection c)
        {
            if (mere != null)
            {
                setValChamp(LiaisonMere, mere.getTuppleID());
            }
            controler(c);
            if (string.IsNullOrEmpty(getTuppleID()) || getTuppleID().Equals("0", StringComparison.OrdinalIgnoreCase))
            {
                construirePK(c);
            }
            insertToTable(c);
            return this;
        }

        public override int updateObject(string u, DbConnection c)
        {
            controlerUpdate(c);
            return updateToTable(c);
        }

        public virtual int deleteObject(string u, DbConnection c)
        {
            controlerDelete(c);
            return deleteToTable(c);
        }
    }

    /// <summary>Mère générique utilisée lorsque la classe mère concrète n'est pas connue.</summary>
    public class ClassMereImplementation : ClassMere
    {
        public override string getAttributIDName() { return "id"; }
        public override string getTuppleID() { return getValColLibelle(); }
    }
}
