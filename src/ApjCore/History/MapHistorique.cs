using System;
using System.Data.Common;

namespace ApjCore.Historique
{
    /// <summary>Portage de historique.MapHistorique.</summary>
    public class MapHistorique : Bean.ClassMAPTable
    {
        public string idHistorique { get; set; }
        public DateTime? dateHistorique { get; set; }
        public string heure { get; set; }
        public string objet { get; set; }
        public string action { get; set; }
        public string idUtilisateur { get; set; }
        public string refObjet { get; set; }

        public override bool isSynchro() { return false; }
        public override bool getEstIndexable() { return false; }

        public MapHistorique()
        {
            setNomTable("historique");
        }

        public MapHistorique(string refe, DateTime? date, string lera, string refOrd, string action, string user, string refObje)
        {
            setNomTable("historique");
            setIdHistorique(refe);
            setDateHistorique(date);
            setHeure(lera);
            setObjet(refOrd);
            setAction(action);
            setIdUtilisateur(user);
            setRefObjet(refObje);
        }

        public MapHistorique(string obje, string action, string user, string refObje)
        {
            setNomTable("historique");
            setNomProcedureSequence("getSeqHistorique");
            setLonguerClePrimaire(10);
            setDateHistorique(Utilitaire.Utilitaire.dateDuJourSql());
            setHeure(Utilitaire.Utilitaire.heureCourante());
            setAction(action);
            setIdUtilisateur(user);
            setRefObjet(refObje);
            setObjet(objet);
        }

        public MapHistorique(string obje, string action, string user, string refObje, DbConnection c)
        {
            setNomTable("historique");
            setNomProcedureSequence("getSeqHistorique");
            setLonguerClePrimaire(10);
            setIdHistorique(makePK(c));
            setDateHistorique(Utilitaire.Utilitaire.dateDuJourSql());
            setHeure(Utilitaire.Utilitaire.heureCourante());
            setAction(action);
            setIdUtilisateur(user);
            setRefObjet(refObje);
            setObjet(objet);
        }

        public override string getTuppleID() { return idHistorique; }
        public override string getAttributIDName() { return "idHistorique"; }

        public override void construirePK(DbConnection c)
        {
            setNomTable("HISTORIQUE");
            preparePk("EX", "getSeqHistorique");
            setLonguerClePrimaire(8);
            setIdHistorique(makePK(c));
        }

        public MapUtilisateur getUtilisateurs()
        {
            return rechercherUtilisateur();
        }

        public MapUtilisateur getUtilisateur()
        {
            return rechercherUtilisateur();
        }

        private MapUtilisateur rechercherUtilisateur()
        {
            try
            {
                MapUtilisateur u = new MapUtilisateur();
                u.setRefuser(Utilitaire.Utilitaire.stringToInt(idUtilisateur));
                MapUtilisateur[] res = (MapUtilisateur[])Bean.CGenUtil.rechercher(u, null, null, "");
                return res != null && res.Length > 0 ? res[0] : null;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return null;
            }
        }

        public void setDateHistorique(DateTime? dateHistorique)
        {
            this.dateHistorique = dateHistorique ?? Utilitaire.Utilitaire.dateDuJourSql();
        }

        public string getObjet() { return objet; }
        public void setObjet(string objet) { this.objet = objet; }

        public string getIdHistorique() { return idHistorique; }
        public void setIdHistorique(string idHistorique) { this.idHistorique = idHistorique; }

        public string getHeure() { return heure; }
        public void setHeure(string heure) { this.heure = heure; }

        public string getAction() { return action; }
        public void setAction(string action) { this.action = action; }

        public string getIdUtilisateur() { return idUtilisateur; }
        public void setIdUtilisateur(string idUtilisateur) { this.idUtilisateur = idUtilisateur; }

        public string getRefObjet() { return refObjet; }
        public void setRefObjet(string refObjet) { this.refObjet = refObjet; }

        public DateTime? getDateHistorique() { return dateHistorique; }
    }
}
