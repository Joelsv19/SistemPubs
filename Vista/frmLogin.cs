
using SistemPubs.Controladores;
using System;
using System.Windows.Forms;

namespace SistemPubs.Vistas
{
    public class frmLogin : Form
    {
        private ControladorAutenticacion controladorAuth;

        private Label lblUsuario;
        private Label lblContraseña;
        private TextBox txtUsuario;
        private TextBox txtContraseña;
        private Button btnIniciarSesion;
        private Button btnCancelar;
        private Label lblIntentos;

        public frmLogin()
        {
            InitializeComponent();
            controladorAuth = new ControladorAutenticacion();
            ActualizarIntentos();
        }

        private void ActualizarIntentos()
        {
            lblIntentos.Text = $"Intentos restantes: {controladorAuth.IntentosRestantes}";
        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contraseña = txtContraseña.Text;

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contraseña))
            {
                MessageBox.Show("Por favor ingrese usuario y contraseña", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (controladorAuth.IniciarSesion(usuario, contraseña))
            {
                MessageBox.Show("¡Inicio de sesión exitoso!", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Abrir formulario principal
                frmPrincipal principal = new frmPrincipal();
                principal.Show();
                this.Hide();
            }
            else
            {
                ActualizarIntentos();

                if (controladorAuth.IntentosRestantes <= 0)
                {
                    MessageBox.Show("Has superado el número máximo de intentos. La aplicación se cerrará.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();
                }
                else
                {
                    MessageBox.Show($"Usuario o contraseña incorrectos. Te quedan {controladorAuth.IntentosRestantes} intentos.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    txtContraseña.Text = "";
                    txtUsuario.Focus();
                }
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Sistema Pubs - Inicio de Sesión";
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void InitializeComponent()
        {
            this.lblUsuario = new Label();
            this.lblContraseña = new Label();
            this.txtUsuario = new TextBox();
            this.txtContraseña = new TextBox();
            this.btnIniciarSesion = new Button();
            this.btnCancelar = new Button();
            this.lblIntentos = new Label();
            this.SuspendLayout();

            // lblUsuario
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Location = new System.Drawing.Point(30, 30);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(46, 13);
            this.lblUsuario.Text = "Usuario:";

            // lblContraseña
            this.lblContraseña.AutoSize = true;
            this.lblContraseña.Location = new System.Drawing.Point(30, 70);
            this.lblContraseña.Name = "lblContraseña";
            this.lblContraseña.Size = new System.Drawing.Size(64, 13);
            this.lblContraseña.Text = "Contraseña:";

            // txtUsuario
            this.txtUsuario.Location = new System.Drawing.Point(100, 27);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(150, 20);

            // txtContraseña
            this.txtContraseña.Location = new System.Drawing.Point(100, 67);
            this.txtContraseña.Name = "txtContraseña";
            this.txtContraseña.PasswordChar = '*';
            this.txtContraseña.Size = new System.Drawing.Size(150, 20);

            // btnIniciarSesion
            this.btnIniciarSesion.Location = new System.Drawing.Point(50, 120);
            this.btnIniciarSesion.Name = "btnIniciarSesion";
            this.btnIniciarSesion.Size = new System.Drawing.Size(90, 30);
            this.btnIniciarSesion.Text = "Iniciar Sesión";
            this.btnIniciarSesion.UseVisualStyleBackColor = true;
            this.btnIniciarSesion.Click += new EventHandler(this.btnIniciarSesion_Click);

            // btnCancelar
            this.btnCancelar.Location = new System.Drawing.Point(160, 120);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(90, 30);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new EventHandler(this.btnCancelar_Click);

            // lblIntentos
            this.lblIntentos.AutoSize = true;
            this.lblIntentos.Location = new System.Drawing.Point(30, 100);
            this.lblIntentos.Name = "lblIntentos";
            this.lblIntentos.Size = new System.Drawing.Size(100, 13);
            this.lblIntentos.Text = "Intentos restantes: 3";

            // frmLogin
            this.ClientSize = new System.Drawing.Size(300, 170);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.lblContraseña);
            this.Controls.Add(this.txtUsuario);
            this.Controls.Add(this.txtContraseña);
            this.Controls.Add(this.btnIniciarSesion);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.lblIntentos);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmLogin";
            this.Text = "Sistema Pubs - Login";
            this.Load += new EventHandler(this.frmLogin_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
