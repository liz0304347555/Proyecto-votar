// =============================================
// VIEWS - FrmMenu CON CANDIDATOS
// Archivo: Views/Forms/FrmMenu.cs  (reemplazar completo)
// =============================================

using System;
using System.Drawing;
using System.Windows.Forms;
using SistemaElectoral.Helpers;
using SistemaElectoral.Models;

namespace SistemaElectoral.Views.Forms
{
    public class FrmMenu : Form
    {
        private Panel panelSidebar, panelContenido, panelHeader;
        private Label lblUsuarioActual, lblHora;
        private Timer timerReloj;
        private Button _btnActivo;

        public FrmMenu()
        {
            InicializarComponentes();
            ClickMenu(null, "Dashboard");
            IniciarReloj();
        }

        private void InicializarComponentes()
        {
            this.Text = "Sistema Electoral Estudiantil";
            this.Size = new Size(1280, 750);
            this.MinimumSize = new Size(1100, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Colores.GrisClaro;
            this.FormClosed += (s, e) => Application.Exit();

            // ===== HEADER =====
            panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Colores.AzulOscuro
            };

            panelHeader.Controls.Add(new Label
            {
                Text = "Sistema Electoral Estudiantil",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Colores.Blanco,
                AutoSize = true,
                Location = new Point(16, 15)
            });

            lblHora = new Label
            {
                Font = Fuentes.Pequeña,
                ForeColor = Color.FromArgb(200, 225, 255),
                AutoSize = true,
                Location = new Point(980, 8)
            };
            panelHeader.Controls.Add(lblHora);

            var sesion = SesionUsuario.Instancia.UsuarioActual;
            lblUsuarioActual = new Label
            {
                Text = "  " + sesion.Nombre + "  [" + sesion.Rol + "]",
                Font = Fuentes.NormalBold,
                ForeColor = Colores.Blanco,
                AutoSize = true,
                Location = new Point(978, 28)
            };
            panelHeader.Controls.Add(lblUsuarioActual);

            var btnCerrar = new Button
            {
                Text = "Salir",
                Font = Fuentes.Normal,
                ForeColor = Colores.Blanco,
                BackColor = Color.FromArgb(183, 28, 28),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(72, 30),
                Location = new Point(1192, 12),
                Cursor = Cursors.Hand
            };
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.Click += (s, e) => { SesionUsuario.Instancia.Cerrar(); new FrmLogin().Show(); this.Close(); };
            panelHeader.Controls.Add(btnCerrar);

            // ===== SIDEBAR =====
            panelSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = Color.FromArgb(25, 60, 110)
            };

            var rol = sesion.Rol;
            int yPos = 14;

            SeccionMenu("MENÚ PRINCIPAL", ref yPos);
            BtnMenu("  Dashboard", ref yPos, () => CargarVista(new UcDashboard(), "Dashboard"));
            BtnMenu("  Emitir Voto", ref yPos, () => CargarVista(new FrmVotaciones(), "Emitir Voto"));
            BtnMenu("  Estadísticas", ref yPos, () => CargarVista(new FrmEstadisticas(), "Estadísticas"));
            BtnMenu("  Planchas", ref yPos, () => CargarVista(new FrmPlanchas(), "Planchas"));
            BtnMenu("  Candidatos", ref yPos, () => CargarVista(new FrmCandidatos(), "Candidatos"));

            if (rol == "Admin" || rol == "Profesor")
            {
                SeccionMenu("ADMINISTRACIÓN", ref yPos);
                BtnMenu("  Usuarios", ref yPos, () => CargarVista(new FrmUsuarios(), "Usuarios"));
                BtnMenu("  Votaciones", ref yPos, () => CargarVista(new FrmGestionVotaciones(), "Votaciones"));
                BtnMenu("  Padrón Electoral", ref yPos, () => CargarVista(new FrmPadron(), "Padrón Electoral"));
                BtnMenu("  Reportes", ref yPos, () => CargarVista(new FrmReportes(), "Reportes"));
            }

            // ===== CONTENIDO =====
            panelContenido = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Colores.GrisClaro,
                AutoScroll = true
            };

            // ORDEN CRÍTICO: Fill → Left → Top
            this.Controls.Add(panelContenido);
            this.Controls.Add(panelSidebar);
            this.Controls.Add(panelHeader);
        }

        private void SeccionMenu(string texto, ref int y)
        {
            panelSidebar.Controls.Add(new Label
            {
                Text = texto,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(150, 190, 240),
                AutoSize = true,
                Location = new Point(14, y + 6)
            });
            y += 28;
        }

        private void BtnMenu(string texto, ref int y, Action accion)
        {
            var btn = new Button
            {
                Text = texto,
                Size = new Size(220, 40),
                Location = new Point(0, y),
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(210, 230, 255),
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Padding = new System.Windows.Forms.Padding(18, 0, 0, 0),
                Cursor = Cursors.Hand,
                Tag = texto.Trim()
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 90, 160);
            btn.FlatAppearance.MouseDownBackColor = Colores.AzulMedio;
            btn.Click += (s, e) => {
                MarcarActivo(btn);
                accion?.Invoke();
            };
            panelSidebar.Controls.Add(btn);
            y += 40;
        }

        private void MarcarActivo(Button btn)
        {
            // Desmarcar anterior
            foreach (Control c in panelSidebar.Controls)
                if (c is Button b)
                {
                    b.BackColor = Color.Transparent;
                    b.ForeColor = Color.FromArgb(210, 230, 255);
                    b.Font = new Font("Segoe UI", 9.5f);
                }
            // Marcar activo
            btn.BackColor = Colores.AzulMedio;
            btn.ForeColor = Colores.Blanco;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _btnActivo = btn;
        }

        private void ClickMenu(Button btn, string nombre)
        {
            CargarVista(new UcDashboard(), nombre);
        }

        private void CargarVista(UserControl control, string nombre)
        {
            panelContenido.Controls.Clear();
            control.Dock = DockStyle.Fill;
            panelContenido.Controls.Add(control);
            this.Text = "Sistema Electoral Estudiantil  —  " + nombre;
        }

        private void IniciarReloj()
        {
            timerReloj = new Timer { Interval = 1000 };
            timerReloj.Tick += (s, e) =>
            {
                if (lblHora != null && !lblHora.IsDisposed)
                    lblHora.Text = DateTime.Now.ToString("dd/MM/yyyy   HH:mm:ss");
            };
            timerReloj.Start();
        }
    }
}