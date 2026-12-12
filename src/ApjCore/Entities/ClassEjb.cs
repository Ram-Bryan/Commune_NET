using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Reflection;
using ApjCore.Abstractions;
using ApjCore.Utilitaire;

namespace ApjCore.Bean
{
    /// <summary>
    /// Portage partiel de bean.ClassEjb : façade EJB générique (recherche/tri/pagination)
    /// adaptée au modèle .NET sans dépendance javax.ejb.
    /// </summary>
    public class ClassEjb
    {
        protected IApjLogger log = new ConsoleApjLogger();
        protected ClassMAPTable modele;
        protected Hashtable request = new Hashtable();
        protected int nbPage = 10;
        protected int numPage = 1;

        public ClassEjb()
        {
        }

        public ClassEjb(ClassMAPTable modele)
        {
            this.modele = modele;
        }

        public ClassMAPTable getModele() { return modele; }
        public void setModele(ClassMAPTable modele) { this.modele = modele; }

        public int getNbPage() { return nbPage; }
        public void setNbPage(int nbPage) { this.nbPage = nbPage; }

        public int getNumPage() { return numPage; }
        public void setNumPage(int numPage) { this.numPage = numPage; }

        public Hashtable getRequest() { return request; }
        public void setRequest(Hashtable request) { this.request = request; }

        public object[] rechercher()
        {
            return rechercher(null, null, "", null);
        }

        public object[] rechercher(string[] colInt, string[] valInt, string apresWhere, DbConnection c)
        {
            if (modele == null)
            {
                throw new Exception("Modèle non défini");
            }
            applyRequest();
            return CGenUtil.rechercher(modele, colInt, valInt, c, apresWhere ?? "");
        }

        public ResultatEtSomme rechercherPage(string[] colInt, string[] valInt, string apresWhere, string[] nomColSomme)
        {
            if (modele == null)
            {
                throw new Exception("Modèle non défini");
            }
            applyRequest();
            return CGenUtil.rechercherPage(modele, colInt, valInt, numPage, apresWhere ?? "", nomColSomme, null, nbPage);
        }

        public ClassMAPTable[] trier(ClassMAPTable[] liste, string[] attributs, string[] sens)
        {
            return AdminGen.trier(liste, attributs, sens);
        }

        public ClassMAPTable findById(string id)
        {
            if (modele == null)
            {
                return null;
            }
            CGenUtil.setValChamp(modele, modele.getFieldByName(modele.getAttributIDName()), id);
            object[] res = CGenUtil.rechercher(modele, null, null, "");
            return res.Length == 0 ? null : (ClassMAPTable)res[0];
        }

        public virtual void insert(ClassMAPTable e)
        {
            e.createObject();
        }

        public virtual void update(ClassMAPTable e)
        {
            e.updateObject();
        }

        public virtual void delete(ClassMAPTable e)
        {
            e.deleteToTableWithHisto(null);
        }

        protected void applyRequest()
        {
            if (modele == null || request == null || request.Count == 0)
            {
                return;
            }
            foreach (DictionaryEntry entry in request)
            {
                string key = entry.Key == null ? null : entry.Key.ToString();
                if (string.IsNullOrEmpty(key))
                {
                    continue;
                }
                PropertyInfo prop = modele.getFieldByName(key);
                if (prop != null)
                {
                    CGenUtil.setValChamp(modele, prop, entry.Value);
                }
            }
        }
    }
}
