using MinaProyectos.Logica;

namespace MinaProyectos.WinForms
{
    public partial class FormPrincipal : Form
    {
        // Instancia de la cartera que vamos a manejar desde la interfaz
        private readonly CarteraProyectos cartera = new();

        public FormPrincipal()
        {
            InitializeComponent();
            CargarComboTipo();
        }

        // Llena el combo con los tipos de proyecto disponibles
        private void CargarComboTipo()
        {
            cmbTipo.DataSource = Enum.GetValues(typeof(TipoProyecto));
        }

        // Boton: agregar un proyecto nuevo a la cartera
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtNombre.Text.Trim();
                double monto = double.Parse(txtMonto.Text.Trim());
                TipoProyecto tipo = (TipoProyecto)cmbTipo.SelectedItem!;

                var proyecto = new ProyectoMinero(nombre, monto, tipo);
                cartera.AgregarProyecto(proyecto);

                ActualizarLista();
                LimpiarCampos();
            }
            catch (FormatException)
            {
                MessageBox.Show("El monto debe ser un numero valido");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Refresca el ListView con los proyectos registrados
        private void ActualizarLista()
        {
            lstProyectos.Items.Clear();

            foreach (var p in cartera.ObtenerTodos())
            {
                var item = new ListViewItem(p.Nombre);
                item.SubItems.Add(p.MontoInversion.ToString("N0"));
                item.SubItems.Add(p.Tipo.ToString());
                lstProyectos.Items.Add(item);
            }

            lblTotal.Text = "Total inversion: US$ " + cartera.CalcularTotalInversion().ToString("N0") + " millones";
        }

        // Limpia los campos de texto despues de agregar
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtMonto.Clear();
            txtNombre.Focus();
        }

        // Boton: buscar un proyecto por nombre
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string nombre = txtBuscar.Text.Trim();
            var proyecto = cartera.BuscarPorNombre(nombre);

            if (proyecto == null)
            {
                MessageBox.Show("No se encontro el proyecto: " + nombre);
                return;
            }

            double porcentaje = cartera.CalcularPorcentajeParticipacion(proyecto);
            MessageBox.Show(
                "Proyecto: " + proyecto.Nombre + Environment.NewLine +
                "Monto: US$ " + proyecto.MontoInversion.ToString("N0") + " millones" + Environment.NewLine +
                "Tipo: " + proyecto.Tipo + Environment.NewLine +
                "Participacion: " + porcentaje.ToString("N1") + "%");
        }
    }
}
