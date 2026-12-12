namespace ApjCore.Bean
{
    /// <summary>Portage de bean.ClassCarte.</summary>
    public abstract class ClassCarte : ClassMAPTable
    {
        public double lattitude { get; set; }
        public double longitude { get; set; }

        public double getLattitude() { return lattitude; }
        public void setLattitude(double lattitude) { this.lattitude = lattitude; }

        public double getLongitude() { return longitude; }
        public void setLongitude(double longitude) { this.longitude = longitude; }
    }
}
