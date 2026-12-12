using System;

namespace ApjCore.Bean
{
    /// <summary>Portage de bean.RoleValidation.</summary>
    public class RoleValidation : ClassMAPTable
    {
        public string id { get; set; }
        public string role { get; set; }
        public string personne { get; set; }
        public string mapping { get; set; }
        public string refObject { get; set; }
        public int niveau { get; set; }
        public int valeurEtat { get; set; }

        public RoleValidation()
        {
            setNomTable("VALIDATION_ROLE");
        }

        public string getId() { return id; }
        public void setId(string id) { this.id = id; }

        public string getRole() { return role; }
        public void setRole(string role) { this.role = role; }

        public string getPersonne() { return personne; }
        public void setPersonne(string personne) { this.personne = personne; }

        public string getMapping() { return mapping; }
        public void setMapping(string mapping) { this.mapping = mapping; }

        public string getRefObject() { return refObject; }
        public void setRefObject(string refObject) { this.refObject = refObject; }

        public int getNiveau() { return niveau; }
        public void setNiveau(int niveau) { this.niveau = niveau; }

        public int getValeurEtat() { return valeurEtat; }
        public void setValeurEtat(int valeurEtat) { this.valeurEtat = valeurEtat; }

        public override string getTuppleID() { return getId(); }
        public override string getAttributIDName() { return "id"; }
    }
}
