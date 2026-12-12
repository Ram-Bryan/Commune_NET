using System;
using System.Collections.Generic;
using System.Data.Common;
using ApjCore.Bean;
using ApjCore.Utilitaire;

namespace ApjCore.Historique
{
    /// <summary>Portage de historique.Historique_valeur.</summary>
    public class Historique_valeur : ClassMAPTable
    {
        public string id { get; set; }
        public string idhisto { get; set; }
        public string refhisto { get; set; }
        public string nom_table { get; set; }
        public string nom_classe { get; set; }
        public string val1 { get; set; }
        public string val2 { get; set; }
        public string val3 { get; set; }
        public string val4 { get; set; }
        public string val5 { get; set; }
        public string val6 { get; set; }
        public string val7 { get; set; }
        public string val8 { get; set; }
        public string val9 { get; set; }
        public string val10 { get; set; }
        public string val11 { get; set; }
        public string val12 { get; set; }
        public string val13 { get; set; }
        public string val14 { get; set; }
        public string val15 { get; set; }
        public string val16 { get; set; }
        public string val17 { get; set; }
        public string val18 { get; set; }
        public string val19 { get; set; }
        public string val20 { get; set; }
        public string val21 { get; set; }
        public string val22 { get; set; }
        public string val23 { get; set; }
        public string val24 { get; set; }
        public string val25 { get; set; }
        public string val26 { get; set; }
        public string val27 { get; set; }
        public string val28 { get; set; }
        public string val29 { get; set; }
        public string val30 { get; set; }
        public string val31 { get; set; }
        public string val32 { get; set; }
        public string val33 { get; set; }
        public string val34 { get; set; }
        public string val35 { get; set; }
        public string val36 { get; set; }
        public string val37 { get; set; }
        public string val38 { get; set; }
        public string val39 { get; set; }
        public string val40 { get; set; }
        public string ipuser { get; set; }

        private string[] getValeursArray()
        {
            List<string> result = new List<string>();
            string[] all = new string[] { val1, val2, val3, val4, val5, val6, val7, val8, val9, val10, val11, val12, val13, val14, val15, val16, val17, val18, val19, val20, val21, val22, val23, val24, val25, val26, val27, val28, val29, val30, val31, val32, val33, val34, val35, val36, val37, val38, val39, val40 };
            foreach (string v in all)
            {
                if (v != null && v.Trim().Length != 0)
                {
                    result.Add(v);
                }
            }
            return result.ToArray();
        }

        public ClassMAPTable toClassMAPtable()
        {
            ClassMAPTable retour = (ClassMAPTable)Activator.CreateInstance(Type.GetType(getNom_classe()));
            Champ[] champs = ListeColonneTable.getFromListe(retour, null);
            string[] valeurs = getValeursArray();
            for (int i = 0; i < champs.Length && i < valeurs.Length; i++)
            {
                if (valeurs[i] == null || valeurs[i].Trim().Length == 0)
                {
                    continue;
                }
                string[] parts = SplitN(valeurs[i], ':', 3);
                string fieldName = parts[0];
                string fieldValue = parts.Length > 1 ? parts[1] : null;
                string fieldLibValue = parts.Length > 2 ? parts[2] : null;
                try
                {
                    if (fieldValue != null && !fieldValue.Trim().Equals("null", StringComparison.OrdinalIgnoreCase))
                    {
                        if (fieldLibValue != null)
                        {
                            retour.setValChamp(fieldName, fieldLibValue);
                        }
                        else
                        {
                            retour.setValChamp(fieldName, fieldValue);
                        }
                    }
                    retour.setIdHistoriqueValeur(getTuppleID());
                    retour.setDateHistoriqueValeur(getDateHistoriqueValeur());
                }
                catch (Exception e)
                {
                    Console.Error.WriteLine("Erreur lors de l'affectation du champ " + fieldName + " avec la valeur " + fieldValue + ": " + e.Message);
                    throw;
                }
            }
            return retour;
        }

        private static string[] SplitN(string value, char sep, int max)
        {
            List<string> parts = new List<string>();
            int start = 0;
            for (int i = 0; i < value.Length && parts.Count < max - 1; i++)
            {
                if (value[i] == sep)
                {
                    parts.Add(value.Substring(start, i - start));
                    start = i + 1;
                }
            }
            parts.Add(value.Substring(start));
            return parts.ToArray();
        }

        public override string getTuppleID() { return id; }
        public override string getAttributIDName() { return "id"; }

        public override void construirePK(DbConnection c)
        {
            preparePk("VAL", "getSeqhistovaleur");
            setId(makePK(c));
        }

        public Historique_valeur()
        {
            setNomTable("historique_valeur");
        }

        public Historique_valeur(string idhisto, string refhisto, string nom_table, string nom_classe)
        {
            setNomTable("historique_valeur");
            setIdhisto(idhisto);
            setRefhisto(refhisto);
            setNom_table(nom_table);
            setNom_classe(nom_classe);
        }

        public Historique_valeur(string idhisto, string refhisto, string nom_table, string nom_classe, string val1, string val2, string val3, string val4, string val5, string val6, string val7, string val8, string val9, string val10, string val11, string val12, string val13, string val14, string val15, string val16, string val17, string val18, string val19, string val20, string val21, string val22, string val23, string val24, string val25, string val26, string val27, string val28, string val29, string val30, string val31, string val32, string val33, string val34, string val35, string val36, string val37, string val38, string val39, string val40)
        {
            setNomTable("historique_valeur");
            setIdhisto(idhisto);
            setRefhisto(refhisto);
            setNom_table(nom_table);
            setNom_classe(nom_classe);
            setVal1(val1);
            setVal2(val2);
            setVal3(val3);
            setVal4(val4);
            setVal5(val5);
            setVal6(val6);
            setVal7(val7);
            setVal8(val8);
            setVal9(val9);
            setVal10(val10);
            setVal11(val11);
            setVal12(val12);
            setVal13(val13);
            setVal14(val14);
            setVal15(val15);
            setVal16(val16);
            setVal17(val17);
            setVal18(val18);
            setVal19(val19);
            setVal20(val20);
            setVal21(val21);
            setVal22(val22);
            setVal23(val23);
            setVal24(val24);
            setVal25(val25);
            setVal26(val26);
            setVal27(val27);
            setVal28(val28);
            setVal29(val29);
            setVal30(val30);
            setVal31(val31);
            setVal32(val32);
            setVal33(val33);
            setVal34(val34);
            setVal35(val35);
            setVal36(val36);
            setVal37(val37);
            setVal38(val38);
            setVal39(val39);
            setVal40(val40);
        }

        public string getId() { return id; }
        public void setId(string id) { this.id = id; }
        public string getIdhisto() { return idhisto; }
        public void setIdhisto(string idhisto) { this.idhisto = idhisto; }
        public string getRefhisto() { return refhisto; }
        public void setRefhisto(string refhisto) { this.refhisto = refhisto; }
        public string getNom_table() { return nom_table; }
        public void setNom_table(string nom_table) { this.nom_table = nom_table; }
        public string getNom_classe() { return nom_classe; }
        public void setNom_classe(string nom_classe) { this.nom_classe = nom_classe; }
        public string getVal1() { return val1; }
        public void setVal1(string v) { val1 = v; }
        public string getVal2() { return val2; }
        public void setVal2(string v) { val2 = v; }
        public string getVal3() { return val3; }
        public void setVal3(string v) { val3 = v; }
        public string getVal4() { return val4; }
        public void setVal4(string v) { val4 = v; }
        public string getVal5() { return val5; }
        public void setVal5(string v) { val5 = v; }
        public string getVal6() { return val6; }
        public void setVal6(string v) { val6 = v; }
        public string getVal7() { return val7; }
        public void setVal7(string v) { val7 = v; }
        public string getVal8() { return val8; }
        public void setVal8(string v) { val8 = v; }
        public string getVal9() { return val9; }
        public void setVal9(string v) { val9 = v; }
        public string getVal10() { return val10; }
        public void setVal10(string v) { val10 = v; }
        public string getVal11() { return val11; }
        public void setVal11(string v) { val11 = v; }
        public string getVal12() { return val12; }
        public void setVal12(string v) { val12 = v; }
        public string getVal13() { return val13; }
        public void setVal13(string v) { val13 = v; }
        public string getVal14() { return val14; }
        public void setVal14(string v) { val14 = v; }
        public string getVal15() { return val15; }
        public void setVal15(string v) { val15 = v; }
        public string getVal16() { return val16; }
        public void setVal16(string v) { val16 = v; }
        public string getVal17() { return val17; }
        public void setVal17(string v) { val17 = v; }
        public string getVal18() { return val18; }
        public void setVal18(string v) { val18 = v; }
        public string getVal19() { return val19; }
        public void setVal19(string v) { val19 = v; }
        public string getVal20() { return val20; }
        public void setVal20(string v) { val20 = v; }
        public string getVal21() { return val21; }
        public void setVal21(string v) { val21 = v; }
        public string getVal22() { return val22; }
        public void setVal22(string v) { val22 = v; }
        public string getVal23() { return val23; }
        public void setVal23(string v) { val23 = v; }
        public string getVal24() { return val24; }
        public void setVal24(string v) { val24 = v; }
        public string getVal25() { return val25; }
        public void setVal25(string v) { val25 = v; }
        public string getVal26() { return val26; }
        public void setVal26(string v) { val26 = v; }
        public string getVal27() { return val27; }
        public void setVal27(string v) { val27 = v; }
        public string getVal28() { return val28; }
        public void setVal28(string v) { val28 = v; }
        public string getVal29() { return val29; }
        public void setVal29(string v) { val29 = v; }
        public string getVal30() { return val30; }
        public void setVal30(string v) { val30 = v; }
        public string getVal31() { return val31; }
        public void setVal31(string v) { val31 = v; }
        public string getVal32() { return val32; }
        public void setVal32(string v) { val32 = v; }
        public string getVal33() { return val33; }
        public void setVal33(string v) { val33 = v; }
        public string getVal34() { return val34; }
        public void setVal34(string v) { val34 = v; }
        public string getVal35() { return val35; }
        public void setVal35(string v) { val35 = v; }
        public string getVal36() { return val36; }
        public void setVal36(string v) { val36 = v; }
        public string getVal37() { return val37; }
        public void setVal37(string v) { val37 = v; }
        public string getVal38() { return val38; }
        public void setVal38(string v) { val38 = v; }
        public string getVal39() { return val39; }
        public void setVal39(string v) { val39 = v; }
        public string getVal40() { return val40; }
        public void setVal40(string v) { val40 = v; }
        public string getIpuser() { return ipuser; }
        public void setIpuser(string ipuser) { this.ipuser = ipuser; }
    }
}
