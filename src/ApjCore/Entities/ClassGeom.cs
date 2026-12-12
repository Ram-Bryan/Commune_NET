namespace ApjCore.Bean
{
    /// <summary>
    /// Portage de bean.ClassGeom.
    /// En Java, le champ est un org.postgis.PGgeometry ; en .NET il est exposé
    /// comme object pour ne pas imposer de package NuGet au socle.
    /// </summary>
    public abstract class ClassGeom : ClassEtat
    {
        private object geom;

        public object getGeom() { return geom; }
        public void setGeom(object geom) { this.geom = geom; }
    }
}
