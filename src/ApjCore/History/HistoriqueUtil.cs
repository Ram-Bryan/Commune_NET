using System;
using System.Data.Common;
using ApjCore.Bean;

namespace ApjCore.Historique
{
    /// <summary>Portage de historique.HistoriqueUtil.</summary>
    public class HistoriqueUtil : GenUtil
    {
        public HistoriqueUtil()
            : base("Historique", "historique.MapHistorique")
        {
            Console.WriteLine("ca y ets");
        }

        public int testException()
        {
            try
            {
                throw new Exception("HistoriqueUtil");
            }
            catch (Exception ex)
            {
                throw new Exception("Exception aty @ " + ex.Message);
            }
        }

        public MapHistorique[] rechercheById(string reference)
        {
            return (MapHistorique[])rechercher(4, reference);
        }

        public MapHistorique[] rechercheActeur(string user)
        {
            return (MapHistorique[])rechercher(6, user);
        }

        public MapHistorique[] rechercheHeureAction(string action, string reference)
        {
            try
            {
                int[] a = new int[] { 4, 5 };
                object[] val = new string[a.Length];
                val[0] = reference;
                val[1] = action;
                return (MapHistorique[])rechercher(a, val);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public MapHistorique[] rechercheByRefDate(string refUser, string daty)
        {
            try
            {
                int[] a = new int[] { 2, 6 };
                object[] val = new string[a.Length];
                val[0] = daty;
                val[1] = refUser;
                return (MapHistorique[])rechercher(a, val);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public MapHistorique[] rechercheHisto(string refUser, string objet, string action, string daty)
        {
            try
            {
                int[] a = new int[] { 2, 4, 5, 6 };
                object[] val = new string[a.Length];
                val[0] = daty;
                val[1] = objet;
                val[2] = action;
                val[3] = refUser;
                return (MapHistorique[])rechercher(a, val);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public MapHistorique[] recherche(int[] numChamp, object[] valeur)
        {
            try
            {
                return (MapHistorique[])rechercher(numChamp, valeur);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public override object[] resultatGen(DbDataReader rs)
        {
            try
            {
                System.Collections.Generic.List<MapHistorique> vect = new System.Collections.Generic.List<MapHistorique>();
                while (rs.Read())
                {
                    DateTime? d = rs.IsDBNull(1) ? (DateTime?)null : rs.GetDateTime(1);
                    vect.Add(new MapHistorique(rs.GetString(0), d, rs.GetString(2), rs.GetString(3), rs.GetString(4), rs.GetString(5), rs.GetString(6)));
                }
                return vect.ToArray();
            }
            catch (Exception s)
            {
                Console.WriteLine("Resultat " + s.Message);
                return null;
            }
        }

        public override object[] resultatLimit(int numBloc, DbDataReader rs)
        {
            return null;
        }
    }
}
