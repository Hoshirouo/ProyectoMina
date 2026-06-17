namespace MinaProyectos.WinForms
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer components = null!;

        // Controles del formulario
        private Label lblTitulo = null!;
        private Label lblNombre = null!;
        private TextBox txtNombre = null!;
        private Label lblMonto = null!;
        private TextBox txtMonto = null!;
        private Label lblTipo = null!;
        private ComboBox cmbTipo = null!;
        private Button btnAgregar = null!;
        private ListView lstProyectos = null!;
        private Label lblTotal = null!;
        private Label lblBuscar = null!;
        private TextBox txtBuscar = null!;
        private Button btnBuscar = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblMonto = new Label();
            txtMonto = new TextBox();
            lblTipo = new Label();
            cmbTipo = new ComboBox();
            btnAgregar = new Button();
            lstProyectos = new ListView();
            lblTotal = new Label();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            btnBuscar = new Button();

            // lblTitulo
            lblTitulo.Text = "Cartera de Proyectos de Inversion Minera 2024";
            lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Size = new Size(500, 30);

            // lblNombre
            lblNombre.Text = "Nombre del proyecto:";
            lblNombre.Location = new Point(20, 60);
            lblNombre.Size = new Size(150, 20);

            // txtNombre
            txtNombre.Location = new Point(180, 57);
            txtNombre.Size = new Size(250, 23);

            // lblMonto
            lblMonto.Text = "Monto (US$ millones):";
            lblMonto.Location = new Point(20, 90);
            lblMonto.Size = new Size(150, 20);

            // txtMonto
            txtMonto.Location = new Point(180, 87);
            txtMonto.Size = new Size(120, 23);

            // lblTipo
            lblTipo.Text = "Tipo de proyecto:";
            lblTipo.Location = new Point(20, 120);
            lblTipo.Size = new Size(150, 20);

            // cmbTipo
            cmbTipo.Location = new Point(180, 117);
            cmbTipo.Size = new Size(150, 23);
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;

            // btnAgregar
            btnAgregar.Text = "Agregar proyecto";
            btnAgregar.Location = new Point(180, 155);
            btnAgregar.Size = new Size(150, 30);
            btnAgregar.Click += btnAgregar_Click;

            // lstProyectos
            lstProyectos.Location = new Point(20, 200);
            lstProyectos.Size = new Size(440, 180);
            lstProyectos.View = View.Details;
            lstProyectos.FullRowSelect = true;
            lstProyectos.Columns.Add("Nombre", 220);
            lstProyectos.Columns.Add("Monto (US$ M)", 110);
            lstProyectos.Columns.Add("Tipo", 100);

            // lblTotal
            lblTotal.Text = "Total inversion: US$ 0 millones";
            lblTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotal.Location = new Point(20, 390);
            lblTotal.Size = new Size(350, 20);

            // lblBuscar
            lblBuscar.Text = "Buscar proyecto:";
            lblBuscar.Location = new Point(20, 425);
            lblBuscar.Size = new Size(120, 20);

            // txtBuscar
            txtBuscar.Location = new Point(150, 422);
            txtBuscar.Size = new Size(200, 23);

            // btnBuscar
            btnBuscar.Text = "Buscar";
            btnBuscar.Location = new Point(360, 421);
            btnBuscar.Size = new Size(100, 25);
            btnBuscar.Click += btnBuscar_Click;

            // FormPrincipal
            ClientSize = new Size(480, 470);
            Text = "Mini Sistema - Cartera de Proyectos Mineros";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Controls.Add(lblTitulo);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(lblMonto);
            Controls.Add(txtMonto);
            Controls.Add(lblTipo);
            Controls.Add(cmbTipo);
            Controls.Add(btnAgregar);
            Controls.Add(lstProyectos);
            Controls.Add(lblTotal);
            Controls.Add(lblBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(btnBuscar);
        }
    }
}
