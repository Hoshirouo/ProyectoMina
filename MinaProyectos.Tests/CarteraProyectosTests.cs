using Microsoft.VisualStudio.TestTools.UnitTesting;
using MinaProyectos.Logica;

namespace MinaProyectos.Tests
{
    [TestClass]
    public class CarteraProyectosTests
    {
        // Verifica que un proyecto agregado se guarda correctamente
        [TestMethod]
        public void AgregarProyecto_GuardaElProyectoEnLaLista()
        {
            var cartera = new CarteraProyectos();
            var proyecto = new ProyectoMinero("Reposicion Ferrobamba", 1753, TipoProyecto.Nuevo);

            cartera.AgregarProyecto(proyecto);

            Assert.AreEqual(1, cartera.ObtenerTodos().Count);
        }

        // Verifica que no se permita agregar un proyecto con nombre vacio
        [TestMethod]
        public void AgregarProyecto_NombreVacio_LanzaExcepcion()
        {
            var cartera = new CarteraProyectos();
            var proyecto = new ProyectoMinero("", 500, TipoProyecto.Nuevo);

            Assert.ThrowsException<ArgumentException>(() => cartera.AgregarProyecto(proyecto));
        }

        // Verifica que no se permita un monto negativo
        [TestMethod]
        public void AgregarProyecto_MontoNegativo_LanzaExcepcion()
        {
            var cartera = new CarteraProyectos();
            var proyecto = new ProyectoMinero("Mina Justa Subterranea", -500, TipoProyecto.Nuevo);

            Assert.ThrowsException<ArgumentException>(() => cartera.AgregarProyecto(proyecto));
        }

        // Verifica que la suma total de inversion sea correcta
        [TestMethod]
        public void CalcularTotalInversion_SumaCorrectamente()
        {
            var cartera = new CarteraProyectos();
            cartera.AgregarProyecto(new ProyectoMinero("Reposicion Ferrobamba", 1753, TipoProyecto.Nuevo));
            cartera.AgregarProyecto(new ProyectoMinero("Coimalache Sulfuros", 598, TipoProyecto.Nuevo));

            double total = cartera.CalcularTotalInversion();

            Assert.AreEqual(2351, total);
        }

        // Verifica que cuente bien la cantidad de proyectos nuevos
        [TestMethod]
        public void ContarPorTipo_CuentaSoloLosNuevos()
        {
            var cartera = new CarteraProyectos();
            cartera.AgregarProyecto(new ProyectoMinero("Reposicion Ferrobamba", 1753, TipoProyecto.Nuevo));
            cartera.AgregarProyecto(new ProyectoMinero("Coimalache Sulfuros", 598, TipoProyecto.Nuevo));
            cartera.AgregarProyecto(new ProyectoMinero("Integracion Coroccohuayco", 1500, TipoProyecto.ModificoMonto));

            int cantidadNuevos = cartera.ContarPorTipo(TipoProyecto.Nuevo);

            Assert.AreEqual(2, cantidadNuevos);
        }

        // Verifica que la busqueda por nombre funcione sin importar mayusculas/minusculas
        [TestMethod]
        public void BuscarPorNombre_EncuentraProyectoExistente()
        {
            var cartera = new CarteraProyectos();
            cartera.AgregarProyecto(new ProyectoMinero("Ampliacion Huancapeti", 345, TipoProyecto.Nuevo));

            var resultado = cartera.BuscarPorNombre("ampliacion huancapeti");

            Assert.IsNotNull(resultado);
            Assert.AreEqual(345, resultado.MontoInversion);
        }

        // Verifica que si el proyecto no existe, devuelva null
        [TestMethod]
        public void BuscarPorNombre_ProyectoNoExiste_DevuelveNull()
        {
            var cartera = new CarteraProyectos();
            cartera.AgregarProyecto(new ProyectoMinero("Ampliacion Huancapeti", 345, TipoProyecto.Nuevo));

            var resultado = cartera.BuscarPorNombre("Proyecto Inexistente");

            Assert.IsNull(resultado);
        }

        // Verifica el calculo de porcentaje de participacion
        [TestMethod]
        public void CalcularPorcentajeParticipacion_CalculaCorrectamente()
        {
            var cartera = new CarteraProyectos();
            var p1 = new ProyectoMinero("Proyecto A", 50, TipoProyecto.Nuevo);
            var p2 = new ProyectoMinero("Proyecto B", 50, TipoProyecto.Nuevo);
            cartera.AgregarProyecto(p1);
            cartera.AgregarProyecto(p2);

            double porcentaje = cartera.CalcularPorcentajeParticipacion(p1);

            Assert.AreEqual(50, porcentaje);
        }
    }
}
