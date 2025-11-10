using System;
using System.Windows.Forms;

namespace SistemPubs.Vistas
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
            this.Text = "Sistema Pubs - Menú Principal";
        }

        private void frmPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult resultado = MessageBox.Show("¿Estás seguro de que quieres salir del sistema?",
                "Confirmar Salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void autoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAutores formularioAutores = new frmAutores();
            formularioAutores.MdiParent = this;
            formularioAutores.Show();
        }

        private void editorialesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditoriales formularioEditoriales = new frmEditoriales();
            formularioEditoriales.MdiParent = this;
            formularioEditoriales.Show();
        }

        private void titulosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTitulos formularioTitulos = new frmTitulos();
            formularioTitulos.MdiParent = this;
            formularioTitulos.Show();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #region Diseño del Formulario Principal
        private void InitializeComponent()
        {
            this.menuPrincipal = new MenuStrip();
            this.archivoToolStripMenuItem = new ToolStripMenuItem();
            this.salirToolStripMenuItem = new ToolStripMenuItem();
            this.tablasToolStripMenuItem = new ToolStripMenuItem();
            this.autoresToolStripMenuItem = new ToolStripMenuItem();
            this.editorialesToolStripMenuItem = new ToolStripMenuItem();
            this.titulosToolStripMenuItem = new ToolStripMenuItem();
            this.tiendasToolStripMenuItem = new ToolStripMenuItem();
            this.empleadosToolStripMenuItem = new ToolStripMenuItem();
            this.ventasToolStripMenuItem = new ToolStripMenuItem();

            // menuPrincipal
            this.menuPrincipal.Items.AddRange(new ToolStripItem[] {
                this.archivoToolStripMenuItem,
                this.tablasToolStripMenuItem
            });
            this.menuPrincipal.Location = new System.Drawing.Point(0, 0);
            this.menuPrincipal.Name = "menuPrincipal";
            this.menuPrincipal.Size = new System.Drawing.Size(800, 24);

            // archivoToolStripMenuItem
            this.archivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                this.salirToolStripMenuItem
            });
            this.archivoToolStripMenuItem.Text = "Archivo";

            // salirToolStripMenuItem
            this.salirToolStripMenuItem.Text = "Salir";
            this.salirToolStripMenuItem.Click += new EventHandler(this.salirToolStripMenuItem_Click);

            // tablasToolStripMenuItem
            this.tablasToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                this.autoresToolStripMenuItem,
                this.editorialesToolStripMenuItem,
                this.titulosToolStripMenuItem,
                this.tiendasToolStripMenuItem,
                this.empleadosToolStripMenuItem,
                this.ventasToolStripMenuItem
            });
            this.tablasToolStripMenuItem.Text = "Tablas";

            // autoresToolStripMenuItem
            this.autoresToolStripMenuItem.Text = "Autores";
            this.autoresToolStripMenuItem.Click += new EventHandler(this.autoresToolStripMenuItem_Click);

            // editorialesToolStripMenuItem
            this.editorialesToolStripMenuItem.Text = "Editoriales";
            this.editorialesToolStripMenuItem.Click += new EventHandler(this.editorialesToolStripMenuItem_Click);

            // titulosToolStripMenuItem
            this.titulosToolStripMenuItem.Text = "Títulos";
            this.titulosToolStripMenuItem.Click += new EventHandler(this.titulosToolStripMenuItem_Click);

            // tiendasToolStripMenuItem
            this.tiendasToolStripMenuItem.Text = "Tiendas";

            // empleadosToolStripMenuItem
            this.empleadosToolStripMenuItem.Text = "Empleados";

            // ventasToolStripMenuItem
            this.ventasToolStripMenuItem.Text = "Ventas";

            // frmPrincipal
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.menuPrincipal);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuPrincipal;
            this.Name = "frmPrincipal";
            this.Text = "Sistema Pubs - Menú Principal";
            this.WindowState = FormWindowState.Maximized;
            this.FormClosing += new FormClosingEventHandler(this.frmPrincipal_FormClosing);
        }

        private MenuStrip menuPrincipal;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
        private ToolStripMenuItem tablasToolStripMenuItem;
        private ToolStripMenuItem autoresToolStripMenuItem;
        private ToolStripMenuItem editorialesToolStripMenuItem;
        private ToolStripMenuItem titulosToolStripMenuItem;
        private ToolStripMenuItem tiendasToolStripMenuItem;
        private ToolStripMenuItem empleadosToolStripMenuItem;
        private ToolStripMenuItem ventasToolStripMenuItem;
        #endregion

        private void menuPrincipal_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}