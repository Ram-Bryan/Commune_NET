using System;
using System.Collections.Generic;
using System.Data.Common;
using ApjCore.Utilitaire;

namespace ApjCore.Bean
{
    /// <summary>
    /// Portage de bean.ClassMere : entité maîtresse avec filles typées (id/idfille/mere).
    /// </summary>
    public abstract class ClassMere : ClassEtat
    {
        private ClassFille[] fille;
        private Champ[] champsFille;

        private string liaisonFille;
        private string nomClasseFille;

        public ClassMere()
        {
            setNombreChamp(10);
        }

        public virtual string getNomTableFille() { return null; }

        public ClassFille[] getFille() { return fille; }
        public void setFille(ClassFille[] fille) { this.fille = null; if (fille == null) return; foreach (ClassFille item in fille) { ajouterFille(item); } }

        public void setFille(List<ClassFille> liste)
        {
            fille = null;
            if (liste == null) return;
            setFille(liste.ToArray());
        }

        public override string[] getMotCles()
        {
            List<string> mots = new List<string>();
            if (base.getMotCles() != null)
            {
                mots.AddRange(base.getMotCles());
            }
            if (fille != null)
            {
                foreach (ClassFille f in fille)
                {
                    if (f == null)
                    {
                        continue;
                    }
                    string[] mf = f.getMotCles();
                    if (mf == null)
                    {
                        continue;
                    }
                    foreach (string m in mf)
                    {
                        if (!mots.Contains(m))
                        {
                            mots.Add(m);
                        }
                    }
                }
            }
            return mots.ToArray();
        }

        public override string getValColLibelle()
        {
            string retour = base.getValColLibelle();
            if (!string.IsNullOrEmpty(retour))
            {
                return retour;
            }
            if (fille != null)
            {
                foreach (ClassFille f in fille)
                {
                    if (f == null)
                    {
                        continue;
                    }
                    string val = f.getValColLibelle();
                    if (!string.IsNullOrEmpty(val))
                    {
                        return val;
                    }
                }
            }
            return "";
        }

        public virtual ClassFille[] getFille(string nomTable, DbConnection c, string apresWhere)
        {
            if (string.IsNullOrEmpty(nomTable))
            {
                return null;
            }
            try
            {
                ClassFille modele = (ClassFille)Activator.CreateInstance(getTypeFille());
                modele.setNomTable(nomTable);
                modele.setMere(getTuppleID());
                object[] res = CGenUtil.rechercher(modele, null, null, c, " " + apresWhere);
                ClassFille[] filles = (ClassFille[])Array.CreateInstance(getTypeFille(), res.Length);
                Array.Copy(res, filles, res.Length);
                return filles;
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e.Message);
                return null;
            }
        }

        public virtual ClassFille[] getFilles(string nomTable, DbConnection c, string apresWhere)
        {
            if (string.IsNullOrEmpty(nomTable))
            {
                return null;
            }
            try
            {
                ClassFille modele = (ClassFille)Activator.CreateInstance(getTypeFille());
                modele.setNomTable(nomTable);
                modele.setMere(getTuppleID());
                object[] res = CGenUtil.rechercher(modele, null, null, c, " " + apresWhere);
                ClassFille[] filles = (ClassFille[])Array.CreateInstance(getTypeFille(), res.Length);
                Array.Copy(res, filles, res.Length);
                return filles;
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e.Message);
                return null;
            }
        }

        protected virtual Type getTypeFille()
        {
            return typeof(ClassFilleImplementation);
        }

        public override ClassMAPTable createObject(string u, DbConnection c)
        {
            ClassMAPTable ret = base.createObject(u, c);
            if (fille == null)
            {
                return ret;
            }
            foreach (ClassFille f in fille)
            {
                string idMereF = f.getValInsert(getLiaisonFille());
                if (string.IsNullOrEmpty(idMereF) || !getTuppleID().Equals(idMereF, StringComparison.OrdinalIgnoreCase))
                {
                    f.setValChamp(getLiaisonFille(), getTuppleID());
                }
                f.createObject(u, c);
            }
            return ret;
        }

        public override ClassMAPTable[] createObject(DbConnection c)
        {
            return new ClassMAPTable[] { createObjectMultiple(null, c) };
        }

        public virtual ClassMAPTable createObjectMultiple(string u, DbConnection c)
        {
            ClassMAPTable ret = base.createObject(u, c);
            if (fille == null)
            {
                return ret;
            }
            createObjectFilleMultiple(u, c);
            return ret;
        }

        public virtual void createObjectFilleMultiple(string u, DbConnection c)
        {
            foreach (ClassFille f in fille)
            {
                string idMereF = f.getValInsert(getLiaisonFille());
                if (string.IsNullOrEmpty(idMereF) || !getTuppleID().Equals(idMereF, StringComparison.OrdinalIgnoreCase))
                {
                    f.setValChamp(getLiaisonFille(), getTuppleID());
                }
                f.createObject(u, c);
            }
        }

        public override ClassMAPTable[] createObjectBatch(DbConnection c)
        {
            try
            {
                if (fille != null)
                {
                    foreach (ClassFille f in fille)
                    {
                        f.setMere(getTuppleID());
                    }
                }
                return base.createObjectBatch(c);
            }
            catch (Exception e)
            {
                throw new Exception("Erreur création objet (batch) : " + e.Message, e);
            }
        }

        /// <summary>Portage de ClassMere.getChamp() : fusionne les champs de la mère et des filles.</summary>
        public Champ[] getChamps()
        {
            List<Champ> result = new List<Champ>();
            Champ[] propres = ListeColonneTable.getFromListe(this, null);
            if (propres != null)
            {
                result.AddRange(propres);
            }
            if (fille != null)
            {
                foreach (ClassFille f in fille)
                {
                    if (f == null)
                    {
                        continue;
                    }
                    Champ[] champsF = f.getChamps();
                    if (champsF == null)
                    {
                        continue;
                    }
                    foreach (Champ ch in champsF)
                    {
                        bool exists = false;
                        foreach (Champ existing in result)
                        {
                            if (string.Equals(existing.getNomColonne(), ch.getNomColonne(), StringComparison.OrdinalIgnoreCase))
                            {
                                exists = true;
                                break;
                            }
                        }
                        if (!exists)
                        {
                            result.Add(ch);
                        }
                    }
                }
            }
            champsFille = result.ToArray();
            return champsFille;
        }

        /// <summary>Portage de ClassMere.save() : sauvegarde de la mère puis des filles.</summary>
        public ClassMAPTable save(ClassMAPTable e, DbConnection c)
        {
            CGenUtil.save(e, c);
            if (fille != null)
            {
                foreach (ClassFille f in fille)
                {
                    f.setMere(getTuppleID());
                    CGenUtil.save(f, c);
                }
            }
            return e;
        }

        public string LiaisonFille
        {
            get { return liaisonFille; }
            set { liaisonFille = value; }
        }

        public string NomClasseFille
        {
            get { return nomClasseFille; }
            set { nomClasseFille = value; }
        }

        public string getLiaisonFille() { return liaisonFille; }
        public void setLiaisonFille(string value) { liaisonFille = value; }
        public string getNomClasseFille() { return nomClasseFille; }
        public void setNomClasseFille(string value) { nomClasseFille = value; }

        public void ajouterFille(ClassFille fille)
        {
            if (fille == null) return;
            fille.setMere(this);
            if (fille == null) return;
            List<ClassFille> liste = new List<ClassFille>();
            if (this.fille != null) liste.AddRange(this.fille);
            liste.Add(fille);
            this.fille = liste.ToArray();
        }

        public void ajouterFille(ClassFille[] nouvellesFilles)
        {
            if (nouvellesFilles == null) return;
            foreach (ClassFille fille in nouvellesFilles) ajouterFille(fille);
        }
    }

    /// <summary>Fille générique utilisée lorsque la classe fille concrète n'est pas connue.</summary>
    public class ClassFilleImplementation : ClassFille
    {
        public ClassFilleImplementation()
        {
        }

        public override string getAttributIDName() { return "idfille"; }
        public override string getTuppleID() { return idfille; }
    }
}
