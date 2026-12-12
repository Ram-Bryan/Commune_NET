using System;
using System.Data.Common;
using ApjCore.Bean;

namespace ApjCore.Utilitaire
{
    /// <summary>Portage de utilitaire.UtilitaireMetier.</summary>
    public static class UtilitaireMetier
    {
        public static string mapperMereToFille(string nomtableMappage, string nomFonctMap, string suffixeMap, string idMere, string idFille, string rem, string montant, string refU, DbConnection c)
        {
            return mapperMereToFille(nomtableMappage, nomFonctMap, suffixeMap, idMere, idFille, rem, montant, refU, "0", c);
        }

        public static string mapperMereToFille(string nomtableMappage, string nomFonctMap, string suffixeMap, string idMere, string idFille, string rem, string montant, string refU, string etat, DbConnection c)
        {
            try
            {
                UnionIntraTable uit = new UnionIntraTable();
                uit.setNomTable(nomtableMappage);
                uit.setId1(idMere);
                uit.setId2(idFille);
                UnionIntraTable[] uu = (UnionIntraTable[])CGenUtil.rechercher(uit, null, null, c, "");
                if (uu.Length > 0)
                {
                    throw new Exception("Objet déjà attribué");
                }
                UnionIntraTable u = new UnionIntraTable(nomtableMappage, nomFonctMap, suffixeMap, idMere, idFille, rem,
                    Utilitaire.stringToDouble(montant), Utilitaire.stringToInt(etat));
                u.insertToTableWithHisto(refU, c);
                return u.getId();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return null;
            }
        }

        public static string mapperMereToFille(string nomtableMappage, string nomFonctMap, string suffixeMap, string idMere, string idFille, string rem, string montant, string refU, string etat)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                return mapperMereToFille(nomtableMappage, nomFonctMap, suffixeMap, idMere, idFille, rem, montant, refU, etat, c);
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public static string mapperMereToFille(string nomtableMappage, string nomFonctMap, string suffixeMap, string idMere, string idFille, string rem, string montant, string refU)
        {
            return mapperMereToFille(nomtableMappage, nomFonctMap, suffixeMap, idMere, idFille, rem, montant, refU, "0");
        }

        public static void deleteMereToFille(string nomtable, string idMere, string idFille, string refU, DbConnection c)
        {
            try
            {
                UnionIntraTable uti = new UnionIntraTable();
                uti.setNomTable(nomtable);
                uti.setId1(idMere);
                uti.setId2(idFille);
                UnionIntraTable[] ui = (UnionIntraTable[])CGenUtil.rechercher(uti, null, null, c, "");
                if (ui != null && ui.Length > 0)
                {
                    ui[0].setNomTable(nomtable);
                    ui[0].deleteToTableWithHisto(refU, c);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                throw new Exception(ex.Message);
            }
        }

        public static string mapperMereToFilleMetier(string nomtableMappage, string nomFonctMap, string suffixeMap, string idMere, string idFille, string rem, string montant, string refU)
        {
            return mapperMereToFilleMetier(nomtableMappage, nomFonctMap, suffixeMap, idMere, idFille, rem, montant, refU, "0");
        }

        public static string mapperMereToFilleMetier(string nomtableMappage, string nomFonctMap, string suffixeMap, string idMere, string idFille, string rem, string montant, string refU, string etat)
        {
            DbConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                return mapperMereToFilleMetier(nomtableMappage, nomFonctMap, suffixeMap, idMere, idFille, rem, montant, refU, etat, c);
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public static string mapperMereToFilleMetier(string nomtableMappage, string nomFonctMap, string suffixeMap, string idMere, string idFille, string rem, string montant, string refU, DbConnection c)
        {
            return mapperMereToFilleMetier(nomtableMappage, nomFonctMap, suffixeMap, idMere, idFille, rem, montant, refU, "0", c);
        }

        public static string mapperMereToFilleMetier(string nomtableMappage, string nomFonctMap, string suffixeMap, string idMere, string idFille, string rem, string montant, string refU, string etat, DbConnection c)
        {
            try
            {
                UnionIntraTable uit = new UnionIntraTable();
                uit.setNomTable(nomtableMappage);
                uit.setId1(idMere);
                uit.setId2(idFille);
                UnionIntraTable[] uu = (UnionIntraTable[])CGenUtil.rechercher(uit, null, null, c, "");
                UnionIntraTable u = new UnionIntraTable(nomtableMappage, nomFonctMap, suffixeMap, idMere, idFille, rem,
                    Utilitaire.stringToDouble(montant), Utilitaire.stringToInt(etat));
                if (uu.Length > 0)
                {
                    throw new Exception("Objet déjà attribué");
                }
                u.insertToTableWithHisto(refU, c);
                return u.getId();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                throw;
            }
        }
    }
}
