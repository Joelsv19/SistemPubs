
using SistemPubs.Controladores;
using System;
using System.Windows.Forms;

namespace SistemaPubs.Vistas
{
    public class frmTiendas : Form
    {
        private readonly ControladorTiendas controladorTiendas;

        private DataGridView dgvTiendas;
        private Button btnActualizar;
        private Label lblTotal;
        private Panel panelBotones;

        public frmTiendas()
        {
            controladorTiendas = new ControladorTiendas();
            InitializeComponent();
            CargarTiendas();
        }

        private void CargarTiendas()
        {
            try
            {
                var tiendas = controladorTiendas.ObtenerTodas();
                dgvTiendas.DataSource = tiendas;
                lblTotal.Text = $"Total de tiendas: {tiendas.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar tiendas: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarTiendas();
        }

        private void InitializeComponent()
        {
            dgvTiendas = new DataGridView();
            btnActualizar = new Button();
            lblTotal = new Label();
            panelBotones = new Panel();

            // Panel de botones
            panelBotones.Dock = DockStyle.Top;
            panelBotones.Height = 50;
            panelBotones.Padding = new Padding(10);
            panelBotones.BackColor = System.Drawing.Color.LightGray;
            panelBotones.Controls.Add(btnActualizar);
            panelBotones.Controls.Add(lblTotal);

            // Botón Actualizar
            btnActualizar.Location = new System.Drawing.Point(10, 10);
            btnActualizar.Size = new System.Drawing.Size(80, 30);
            btnActualizar.Text = "Actualizar";
            btnActualizar.Click += new EventHandler(btnActualizar_Click);

            // Label total
            lblTotal.AutoSize = true;
            lblTotal.Location = new System.Drawing.Point(120, 18);
            lblTotal.Text = "Total de tiendas: 0";

            // DataGridView
            dgvTiendas.Dock = DockStyle.Fill;
            dgvTiendas.ReadOnly = true;
            dgvTiendas.AllowUserToAddRows = false;
            dgvTiendas.AllowUserToDeleteRows = false;
            dgvTiendas.MultiSelect = false;
            dgvTiendas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTiendas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Formulario
            this.ClientSize = new System.Drawing.Size(700, 450);
            this.Controls.Add(dgvTiendas);
            this.Controls.Add(panelBotones);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Text = "Gestión de Tiendas";
        }
    }
}
