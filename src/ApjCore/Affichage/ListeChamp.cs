using System;
using System.Collections.Generic;

namespace ApjCore.Affichage
{
    public class ListeChamp
    {
        private Champ[] listeChamp = new Champ[0];
        private Formulaire formu;

        public ListeChamp(IEnumerable<Champ> fields)
        {
            setListeChamp(fields);
        }

        public ListeChamp(Formulaire formulaire, IEnumerable<Champ> fields)
        {
            formu = formulaire;
            setListeChamp(fields);
        }

        public Formulaire getFormu() { return formu; }
        public void setFormu(Formulaire value) { formu = value; }
        public Champ[] getListeChamp() { return listeChamp; }
        public void setListeChamp(IEnumerable<Champ> fields) { listeChamp = fields == null ? new Champ[0] : new List<Champ>(fields).ToArray(); }
        public void setListeChamp(Champ[] fields) { listeChamp = fields ?? new Champ[0]; }

        public void setVisible(bool visible) { Champ.setVisible(listeChamp, visible); }

        public void setValeur(object value)
        {
            string text = Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture);
            foreach (Champ champ in listeChamp) champ.setValeur(text);
        }

        public void setAutre(string autre)
        {
            foreach (Champ champ in listeChamp) champ.setAutre(autre);
        }
    }
}