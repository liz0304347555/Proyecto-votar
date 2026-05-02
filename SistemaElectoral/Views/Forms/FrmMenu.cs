// =============================================
// VIEWS - FrmMenu (Ventana Principal con sidebar)
// Archivo: Views/Forms/FrmMenu.cs
// =============================================

using System;
using System.Drawing;
using System.Windows.Forms;
using SistemaElectoral.Helpers;
using SistemaElectoral.Models;

namespace SistemaElectoral.Views.Forms
{
    public partial class FrmMenu : Form
    {
        private Panel panelSidebar, panelContenido, panelHeader;
        private Label lblUsuarioActual, lblRol, lblHora;
        private Timer timerReloj;

        public FrmMenu()
        {
            InicializarComponentes();
            CargarDashboard();
            IniciarReloj();
        }

        private void InicializarComponentes()
        {
            this.Text = "Sistema Electoral Estudiantil";
            this.Size = new Size(1200, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1000, 620);
            this.BackColor = Colores.GrisClaro;
            this.FormClosed += (s, e) => Application.Exit();

            // ===== HEADER =====
            panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Colores.AzulOscuro
            };

            var lblApp = new Label
            {
                Text = "🗳  Sistema Electoral Estudiantil",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Colores.Blanco,
                AutoSize = true,
                Location = new Point(12, 14)
            };
            panelHeader.Controls.Add(lblApp);

            lblHora = new Label
            {
                Font = Fuentes.Normal,
                ForeColor = Color.FromArgb(200, 225, 255),
                AutoSize = true,
                Location = new Point(950, 8)
            };
            panelHeader.Controls.Add(lblHora);

            var sesion = SesionUsuario.Instancia.UsuarioActual;
            lblUsuarioActual = new Label
            {
                Text = $"👤  {sesion.Nombre}",
                Font = Fuentes.NormalBold,
                ForeColor = Colores.Blanco,
                AutoSize = true,
                Location = new Point(950, 28)
            };
            panelHeader.Controls.Add(lblUsuarioActual);

            var btnCerrar = new Button
            {
                Text = "⏻  Salir",
                Font = Fuentes.Normal,
                ForeColor = Colores.Blanco,
                BackColor = Color.FromArgb(183, 28, 28),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(85, 30),
                Location = new Point(1090, 12),
                Cursor = Cursors.Hand
            };
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.Click += (s, e) => {
                SesionUsuario.Instancia.Cerrar();
                new FrmLogin().Show();
                this.Close();
            };
            panelHeader.Controls.Add(btnCerrar);
            this.Controls.Add(panelHeader);

            // ===== SIDEBAR =====
            panelSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = Color.FromArgb(25, 60, 110)
            };

            var lblMenu = new Label
            {
                Text = "MENÚ PRINCIPAL",
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(150, 190, 240),
                AutoSize = true,
                Location = new Point(15, 18)
            };
            panelSidebar.Controls.Add(lblMenu);

            // Items del sidebar
            var rol = SesionUsuario.Instancia.UsuarioActual.Rol;
            int yPos = 44;

            AgregarItemMenu("🏠  Dashboard", yPos, () => CargarDashboard()); yPos += 46;
            AgregarItemMenu("🗳  Emitir Voto", yPos, () => CargarVista(new FrmVotaciones())); yPos += 46;
            AgregarItemMenu("📊  Estadísticas", yPos, () => CargarVista(new FrmEstadisticas())); yPos += 46;
            AgregarItemMenu("📋  Planchas", yPos, () => CargarVista(new FrmPlanchas())); yPos += 46;

            if (rol == "Admin" || rol == "Profesor")
            {
                // Separador
                var sep1 = new Label
                {
                    Text = "ADMINISTRACIÓN",
                    Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                    ForeColor = Color.FromArgb(150, 190, 240),
                    AutoSize = true,
                    Location = new Point(15, yPos + 8)
                };
                panelSidebar.Controls.Add(sep1);
                yPos += 32;

                AgregarItemMenu("👥  Usuarios", yPos, () => CargarVista(new FrmUsuarios())); yPos += 46;
                AgregarItemMenu("📅  Votaciones", yPos, () => CargarVista(new FrmGestionVotaciones())); yPos += 46;
                AgregarItemMenu("📰  Padrón Electoral", yPos, () => CargarVista(new FrmPadron())); yPos += 46;
                AgregarItemMenu("📈  Reportes", yPos, () => CargarVista(new FrmReportes())); yPos += 46;
            }

            this.Controls.Add(panelSidebar);

            // ===== CONTENIDO =====
            panelContenido = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Colores.GrisClaro,
                Padding = new Padding(16)
            };
            this.Controls.Add(panelContenido);
        }

        private void AgregarItemMenu(string texto, int y, Action accion)
        {
            var btn = new Button
            {
                Text = texto,
                Size = new Size(220, 42),
                Location = new Point(0, y),
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(210, 230, 255),
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 90, 160);
            btn.FlatAppearance.MouseDownBackColor = Colores.AzulMedio;
            btn.Click += (s, e) => accion?.Invoke();
            panelSidebar.Controls.Add(btn);
        }

        private void CargarVista(UserControl control)
        {
            panelContenido.Controls.Clear();
            control.Dock = DockStyle.Fill;
            panelContenido.Controls.Add(control);
        }

        private void CargarDashboard()
        {
            panelContenido.Controls.Clear();
            var dash = new UcDashboard();
            dash.Dock = DockStyle.Fill;
            panelContenido.Controls.Add(dash);
        }

        private void IniciarReloj()
        {
            timerReloj = new Timer { Interval = 1000 };
            timerReloj.Tick += (s, e) =>
            {
                lblHora.Text = DateTime.Now.ToString("dd/MM/yyyy  HH:mm:ss");
            };
            timerReloj.Start();
        }
    }
}