namespace MinaProyectos.Logica
{
    public class CarteraProyectos
    {
        private readonly List<ProyectoMinero> proyectos = new();

        // Agrega un proyecto a la cartera
        public void AgregarProyecto(ProyectoMinero proyecto)
        {
            if (proyecto == null)
                throw new ArgumentNullException(nameof(proyecto));

            if (string.IsNullOrWhiteSpace(proyecto.Nombre))
                throw new ArgumentException("El nombre del proyecto no puede estar vacio");

            if (proyecto.MontoInversion < 0)
                throw new ArgumentException("El monto no puede ser negativo");

            proyectos.Add(proyecto);
        }

        // Devuelve todos los proyectos registrados
        public List<ProyectoMinero> ObtenerTodos()
        {
            return proyectos;
        }

        // Suma el monto de inversion de toda la cartera
        public double CalcularTotalInversion()
        {
            double total = 0;
            foreach (var p in proyectos)
                total += p.MontoInversion;

            return total;
        }

        // Cuenta cuantos proyectos hay de un tipo especifico
        public int ContarPorTipo(TipoProyecto tipo)
        {
            int contador = 0;
            foreach (var p in proyectos)
            {
                if (p.Tipo == tipo)
                    contador++;
            }
            return contador;
        }

        // Busca un proyecto por nombre (devuelve null si no existe)
        public ProyectoMinero? BuscarPorNombre(string nombre)
        {
            foreach (var p in proyectos)
            {
                if (p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
                    return p;
            }
            return null;
        }

        // Calcula el porcentaje que representa un proyecto dentro del total
        public double CalcularPorcentajeParticipacion(ProyectoMinero proyecto)
        {
            double total = CalcularTotalInversion();
            if (total == 0)
                return 0;

            return (proyecto.MontoInversion / total) * 100;
        }
    }
}
