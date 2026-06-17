namespace MinaProyectos.Logica
{
    // Tipos de proyecto segun la lectura
    public enum TipoProyecto
    {
        Nuevo,
        MantieneMonto,
        ModificoMonto
    }

    public class ProyectoMinero
    {
        public string Nombre { get; set; }
        public double MontoInversion { get; set; } // en millones de USD
        public TipoProyecto Tipo { get; set; }

        public ProyectoMinero(string nombre, double montoInversion, TipoProyecto tipo)
        {
            Nombre = nombre;
            MontoInversion = montoInversion;
            Tipo = tipo;
        }
    }
}
