


using SistemPubs.Controladores;
using System;
using System.Windows.Forms;

namespace SistemaPubs.Vistas
{
    public class frmTitulos : Form
    {
        private readonly ControladorTitulos controladorTitulos;

        private DataGridView dgvTitulos;
        private Button btnActualizar;
        private Button btnFiltrar;
        private Label lblTotal;
        private Label lblFiltro;
        private ComboBox cmbTipo;
        private Panel panelBotones;
        private Panel panelFiltros;

        public frmTitulos()
        {
            controladorTitulos = new ControladorTitulos();
            InitializeComponent();
            CargarTitulos();
            CargarFiltros();
        }

        private void CargarTitulos()
        {
            try
            {
                var titulos = controladorTitulos.ObtenerTodos();
                dgvTitulos.DataSource = titulos;
                lblTotal.Text = $"Total de títulos: {titulos.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar títulos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarFiltros()
        {
            try
            {
                var tipos = controladorTitulos.ObtenerTipos();
                cmbTipo.Items.Clear();
                cmbTipo.Items.Add("Todos los tipos");
                foreach (var tipo in tipos)
                    cmbTipo.Items.Add(tipo);
                cmbTipo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar filtros: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarTitulos();
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Funcionalidad de filtrado por tipo aún no implementada",
                "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void InitializeComponent()
        {
            this.dgvTitulos = new DataGridView();
            this.btnActualizar = new Button();
            this.btnFiltrar = new Button();
            this.lblTotal = new Label();
            this.lblFiltro = new Label();
            this.cmbTipo = new ComboBox();
            this.panelBotones = new Panel();
            this.panelFiltros = new Panel();

            // Panel botones
            panelBotones.Dock = DockStyle.Top;
            panelBotones.Height = 50;
            panelBotones.Padding = new Padding(10);
            panelBotones.BackColor = System.Drawing.Color.LightGray;
            panelBotones.Controls.Add(btnActualizar);
            panelBotones.Controls.Add(lblTotal);

            // Panel filtros
            panelFiltros.Dock = DockStyle.Top;
            panelFiltros.Height = 50;
            panelFiltros.Padding = new Padding(10);
            panelFiltros.BackColor = System.Drawing.Color.LightSteelBlue;
            panelFiltros.Controls.Add(lblFiltro);
            panelFiltros.Controls.Add(cmbTipo);
            panelFiltros.Controls.Add(btnFiltrar);

            // Botón Actualizar
            btnActualizar.Location = new System.Drawing.Point(10, 10);
            btnActualizar.Size = new System.Drawing.Size(90, 30);
            btnActualizar.Text = "Actualizar";
            btnActualizar.Click += new EventHandler(btnActualizar_Click);

            // Botón Filtrar
            btnFiltrar.Location = new System.Drawing.Point(250, 12);
            btnFiltrar.Size = new System.Drawing.Size(80, 25);
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.Click += new EventHandler(btnFiltrar_Click);

            // Label total
            lblTotal.AutoSize = true;
            lblTotal.Location = new System.Drawing.Point(120, 18);
            lblTotal.Text = "Total de títulos: 0";

            // Label filtro
            lblFiltro.AutoSize = true;
            lblFiltro.Location = new System.Drawing.Point(20, 17);
            lblFiltro.Text = "Filtrar por tipo:";

            // ComboBox tipo
            cmbTipo.Location = new System.Drawing.Point(120, 14);
            cmbTipo.Size = new System.Drawing.Size(120, 21);

            // DataGridView
            dgvTitulos.Dock = DockStyle.Fill;
            dgvTitulos.Location = new System.Drawing.Point(0, 100);
            dgvTitulos.ReadOnly = true;
            dgvTitulos.AllowUserToAddRows = false;
            dgvTitulos.AllowUserToDeleteRows = false;
            dgvTitulos.MultiSelect = false;
            dgvTitulos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTitulos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Formulario
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(dgvTitulos);
            this.Controls.Add(panelFiltros);
            this.Controls.Add(panelBotones);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Text = "Gestión de Títulos";
        }
    }
}
