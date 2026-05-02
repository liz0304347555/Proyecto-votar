// =============================================
// VIEWS - FrmLogin
// Archivo: Views/Forms/FrmLogin.cs
// =============================================

using System;
using System.Drawing;
using System.Windows.Forms;
using SistemaElectoral.Controllers;
using SistemaElectoral.Helpers;
using SistemaElectoral.Models;

namespace SistemaElectoral.Views.Forms
{
    public partial class FrmLogin : Form
    {
        private TextBox txtUsuario, txtPassword;
        private Button btnIngresar;
        private Label lblError;
        private PictureBox picLogo;

        private readonly UsuarioController _ctrl = new UsuarioController();

        public FrmLogin()
        {
            InicializarComponentes();
        }

        private void InicializarComponentes()
        {
            this.Text = "Sistema Electoral Estudiantil — Iniciar Sesión";
            this.Size = new Size(440, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Colores.Blanco;

            // Panel izquierdo decorativo
            var panelLateral = new Panel
            {
                Dock = DockStyle.Left,
                Width = 8,
                BackColor = Colores.AzulOscuro
            };
            this.Controls.Add(panelLateral);

            // Panel superior con degradado azul
            var panelTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 140,
                BackColor = Colores.AzulOscuro
            };
            this.Controls.Add(panelTop);

            // Icono/logo en el panel superior
            var lblIcono = new Label
            {
                Text = "🗳",
                Font = new Font("Segoe UI Emoji", 36f),
                ForeColor = Colores.Blanco,
                AutoSize = true,
                Location = new Point(170, 15)
            };
            panelTop.Controls.Add(lblIcono);

            var lblSistema = new Label
            {
                Text = "SISTEMA ELECTORAL",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Colores.Blanco,
                AutoSize = true,
                Location = new Point(95, 85)
            };
            panelTop.Controls.Add(lblSistema);

            var lblEstudiantil = new Label
            {
                Text = "Estudiantil",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(200, 220, 255),
                AutoSize = true,
                Location = new Point(165, 113)
            };
            panelTop.Controls.Add(lblEstudiantil);

            // ---- Formulario ----
            int yBase = 165;

            var lblTitle = new Label
            {
                Text = "Iniciar Sesión",
                Font = Fuentes.SubTitulo,
                ForeColor = Colores.AzulOscuro,
                AutoSize = true,
                Location = new Point(30, yBase)
            };
            this.Controls.Add(lblTitle);

            var lblUser = UIHelper.CrearLabel("Usuario:", Fuentes.NormalBold, Colores.GrisTexto);
            lblUser.Location = new Point(30, yBase + 38);
            this.Controls.Add(lblUser);

            txtUsuario = UIHelper.CrearTextBox(360);
            txtUsuario.Location = new Point(30, yBase + 58);
            txtUsuario.Font = Fuentes.Grande;
            txtUsuario.Height = 32;
            this.Controls.Add(txtUsuario);

            var lblPass = UIHelper.CrearLabel("Contraseña:", Fuentes.NormalBold, Colores.GrisTexto);
            lblPass.Location = new Point(30, yBase + 100);
            this.Controls.Add(lblPass);

            txtPassword = UIHelper.CrearTextBox(360);
            txtPassword.Location = new Point(30, yBase + 120);
            txtPassword.Font = Fuentes.Grande;
            txtPassword.Height = 32;
            txtPassword.PasswordChar = '●';
            this.Controls.Add(txtPassword);

            lblError = new Label
            {
                Text = "",
                Font = Fuentes.Normal,
                ForeColor = Colores.Rojo,
                AutoSize = true,
                Location = new Point(30, yBase + 165)
            };
            this.Controls.Add(lblError);

            btnIngresar = UIHelper.BtnPrimario("  INGRESAR  ", 370);
            btnIngresar.Location = new Point(30, yBase + 190);
            btnIngresar.Height = 42;
            btnIngresar.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnIngresar.Click += BtnIngresar_Click;
            this.Controls.Add(btnIngresar);

            var lblVersion = new Label
            {
                Text = "v1.0 — Credenciales demo: admin / admin123",
                Font = Fuentes.Pequeña,
                ForeColor = Colores.GrisMedio,
                AutoSize = true,
                Location = new Point(30, yBase + 250)
            };
            this.Controls.Add(lblVersion);

            // Enter = login
            this.AcceptButton = btnIngresar;
        }

        private void BtnIngresar_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            btnIngresar.Enabled = false;
            btnIngresar.Text = "Verificando...";

            try
            {
                var usuario = _ctrl.Login(txtUsuario.Text.Trim(), txtPassword.Text.Trim());
                if (usuario != null)
                {
                    SesionUsuario.Instancia.UsuarioActual = usuario;
                    var menu = new FrmMenu();
                    menu.Show();
                    this.Hide();
                }
                else
                {
                    lblError.Text = "✖ Usuario o contraseña incorrectos.";
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                lblError.Text = $"✖ Error de conexión: {ex.Message}";
            }
            finally
            {
                btnIngresar.Enabled = true;
                btnIngresar.Text = "  INGRESAR  ";
            }
        }
    }
}