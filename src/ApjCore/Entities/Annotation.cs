using System;

namespace ApjCore.Bean
{
    /// <summary>
    /// Portage de l'annotation Java bean.Annotation (libelle).
    /// En C#, elle est émulée par LibelleAffichageAttribute, mais on conserve
    /// un type dédié pour la compatibilité des signatures.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class Annotation : Attribute
    {
        public string Libelle { get; }

        public Annotation(string libelle)
        {
            Libelle = libelle;
        }

        public string libelle() { return Libelle; }
    }
}
