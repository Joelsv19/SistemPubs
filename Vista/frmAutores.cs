using SistemPubs.Controladores;
using SistemPubs.Modelos;
using System;
using System.Windows.Forms;

namespace SistemaPubs.Vistas
{
    public class frmAutores : Form
    {
        private ControladorAutores controladorAutores;

        private DataGridView dgvAutores;
        private Button btnNuevo;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnActualizar;
        private Label lblTotal;
        private Panel panelBotones;

        public frmAutores()
        {
            InitializeComponent();
            controladorAutores = new ControladorAutores();
            CargarAutores();
        }

        private void CargarAutores()
        {
            try
            {
                var autores = controladorAutores.ObtenerTodos();
                dgvAutores.DataSource = autores;
                lblTotal.Text = $"Total de autores: {autores.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar autores: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Funcionalidad para agregar nuevo autor", "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Funcionalidad para editar autor", "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Funcionalidad para eliminar autor", "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarAutores();
        }

        private void InitializeComponent()
        {
            this.dgvAutores = new DataGridView();
            this.btnNuevo = new Button();
            this.btnEditar = new Button();
            this.btnEliminar = new Button();
            this.btnActualizar = new Button();
            this.lblTotal = new Label();
            this.panelBotones = new Panel();

            // panelBotones
            this.panelBotones.Dock = DockStyle.Top;
            this.panelBotones.Height = 50;
            this.panelBotones.Padding = new Padding(5);
            this.panelBotones.BackColor = System.Drawing.Color.LightGray;
            this.panelBotones.Controls.Add(this.btnNuevo);
            this.panelBotones.Controls.Add(this.btnEditar);
            this.panelBotones.Controls.Add(this.btnEliminar);
            this.panelBotones.Controls.Add(this.btnActualizar);
            this.panelBotones.Controls.Add(this.lblTotal);

            // dgvAutores
            this.dgvAutores.Dock = DockStyle.Fill;
            this.dgvAutores.Location = new System.Drawing.Point(0, 50);
            this.dgvAutores.Name = "dgvAutores";
            this.dgvAutores.ReadOnly = true;
            this.dgvAutores.Size = new System.Drawing.Size(600, 350);
            this.dgvAutores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAutores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // btnNuevo
            this.btnNuevo.Location = new System.Drawing.Point(10, 10);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(80, 30);
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.Click += new EventHandler(this.btnNuevo_Click);

            // btnEditar
            this.btnEditar.Location = new System.Drawing.Point(100, 10);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(80, 30);
            this.btnEditar.Text = "Editar";
            this.btnEditar.Click += new EventHandler(this.btnEditar_Click);

            // btnEliminar
            this.btnEliminar.Location = new System.Drawing.Point(190, 10);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(80, 30);
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Click += new EventHandler(this.btnEliminar_Click);

            // btnActualizar
            this.btnActualizar.Location = new System.Drawing.Point(280, 10);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(80, 30);
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.Click += new EventHandler(this.btnActualizar_Click);

            // lblTotal
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(400, 18);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Text = "Total de autores: 0";

            // frmAutores
            this.ClientSize = new System.Drawing.Size(600, 400);
            this.Controls.Add(this.dgvAutores);
            this.Controls.Add(this.panelBotones);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "frmAutores";
            this.Text = "Gestión de Autores";
        }
    }
}
