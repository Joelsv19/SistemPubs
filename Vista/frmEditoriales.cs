
using SistemPubs.Controladores;
using System;
using System.Windows.Forms;

namespace SistemaPubs.Vistas
{
    public partial class frmEditoriales : Form
    {
        private readonly ControladorEditoriales controladorEditoriales;

        public frmEditoriales()
        {
            InitializeComponent();
            controladorEditoriales = new ControladorEditoriales();
            CargarEditoriales();
        }

        /// <summary>
        /// Carga todas las editoriales en el DataGridView.
        /// </summary>
        private void CargarEditoriales()
        {
            try
            {
                var editoriales = controladorEditoriales.ObtenerTodas();
                dgvEditoriales.DataSource = editoriales;
                lblTotal.Text = $"Total de editoriales: {editoriales.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar las editoriales: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Refresca la lista de editoriales.
        /// </summary>
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarEditoriales();
        }

        #region Diseño del Formulario de Editoriales
        private void InitializeComponent()
        {
            this.dgvEditoriales = new DataGridView();
            this.btnActualizar = new Button();
            this.lblTotal = new Label();
            this.panelBotones = new Panel();

            // === DataGridView ===
            this.dgvEditoriales.Dock = DockStyle.Fill;
            this.dgvEditoriales.Location = new System.Drawing.Point(0, 50);
            this.dgvEditoriales.Name = "dgvEditoriales";
            this.dgvEditoriales.Size = new System.Drawing.Size(700, 400);
            this.dgvEditoriales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEditoriales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvEditoriales.ReadOnly = true;
            this.dgvEditoriales.AllowUserToAddRows = false;
            this.dgvEditoriales.AllowUserToDeleteRows = false;
            this.dgvEditoriales.MultiSelect = false;

            // === Panel superior ===
            this.panelBotones.Dock = DockStyle.Top;
            this.panelBotones.Height = 50;
            this.panelBotones.Padding = new Padding(10);
            this.panelBotones.BackColor = System.Drawing.Color.LightGray;

            // === Botón Actualizar ===
            this.btnActualizar.Location = new System.Drawing.Point(10, 10);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(90, 30);
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = true;
            this.btnActualizar.Click += new EventHandler(this.btnActualizar_Click);

            // === Label Total ===
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(120, 18);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Text = "Total de editoriales: 0";

            // === Agregar controles al panel ===
            this.panelBotones.Controls.Add(this.btnActualizar);
            this.panelBotones.Controls.Add(this.lblTotal);

            // === Configuración del formulario ===
            this.ClientSize = new System.Drawing.Size(700, 450);
            this.Controls.Add(this.dgvEditoriales);
            this.Controls.Add(this.panelBotones);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Gestión de Editoriales";

            // === Finaliza el diseño ===
            ((System.ComponentModel.ISupportInitialize)(this.dgvEditoriales)).EndInit();
        }

        // === Controles ===
        private DataGridView dgvEditoriales;
        private Button btnActualizar;
        private Label lblTotal;
        private Panel panelBotones;
        #endregion
    }
}
