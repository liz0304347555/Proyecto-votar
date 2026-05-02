// =============================================
// HELPERS - Utilidades de UI y Estilos
// Archivo: Helpers/UIHelper.cs
// =============================================

using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaElectoral.Helpers
{
    public static class Colores
    {
        // Paleta institucional azul/blanco
        public static readonly Color AzulOscuro = Color.FromArgb(13, 71, 161);
        public static readonly Color AzulMedio = Color.FromArgb(21, 101, 192);
        public static readonly Color AzulClaro = Color.FromArgb(66, 165, 245);
        public static readonly Color AzulPale = Color.FromArgb(227, 242, 253);
        public static readonly Color Blanco = Color.White;
        public static readonly Color GrisClaro = Color.FromArgb(245, 245, 245);
        public static readonly Color GrisMedio = Color.FromArgb(189, 189, 189);
        public static readonly Color GrisTexto = Color.FromArgb(97, 97, 97);
        public static readonly Color Verde = Color.FromArgb(46, 125, 50);
        public static readonly Color VerdePale = Color.FromArgb(232, 245, 233);
        public static readonly Color Rojo = Color.FromArgb(183, 28, 28);
        public static readonly Color RojoPale = Color.FromArgb(255, 235, 238);
        public static readonly Color Naranja = Color.FromArgb(230, 81, 0);
        public static readonly Color NaranjaPale = Color.FromArgb(255, 243, 224);
        public static readonly Color Negro = Color.FromArgb(33, 33, 33);
    }

    public static class Fuentes
    {
        public static readonly Font Titulo = new Font("Segoe UI", 18f, FontStyle.Bold);
        public static readonly Font SubTitulo = new Font("Segoe UI", 13f, FontStyle.Bold);
        public static readonly Font Normal = new Font("Segoe UI", 9f);
        public static readonly Font NormalBold = new Font("Segoe UI", 9f, FontStyle.Bold);
        public static readonly Font Pequeña = new Font("Segoe UI", 8f);
        public static readonly Font Grande = new Font("Segoe UI", 11f);
        public static readonly Font GrandeBold = new Font("Segoe UI", 11f, FontStyle.Bold);
        public static readonly Font Icono = new Font("Segoe UI Symbol", 16f);
    }

    public static class UIHelper
    {
        // ---- Botones ----
        public static Button CrearBoton(string texto, Color fondo, Color frente,
                                        int ancho = 120, int alto = 36)
        {
            var btn = new Button
            {
                Text = texto,
                BackColor = fondo,
                ForeColor = frente,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(ancho, alto),
                Font = Fuentes.NormalBold,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor =
                ControlPaint.Light(fondo, 0.15f);
            return btn;
        }

        public static Button BtnPrimario(string texto, int ancho = 130) =>
            CrearBoton(texto, Colores.AzulOscuro, Colores.Blanco, ancho);

        public static Button BtnSecundario(string texto, int ancho = 130) =>
            CrearBoton(texto, Colores.GrisClaro, Colores.Negro, ancho);

        public static Button BtnPeligro(string texto, int ancho = 130) =>
            CrearBoton(texto, Colores.Rojo, Colores.Blanco, ancho);

        public static Button BtnExito(string texto, int ancho = 130) =>
            CrearBoton(texto, Colores.Verde, Colores.Blanco, ancho);

        // ---- Labels ----
        public static Label CrearLabel(string texto, Font fuente = null, Color? color = null)
        {
            return new Label
            {
                Text = texto,
                Font = fuente ?? Fuentes.Normal,
                ForeColor = color ?? Colores.Negro,
                AutoSize = true
            };
        }

        // ---- TextBox ----
        public static TextBox CrearTextBox(int ancho = 200)
        {
            var txt = new TextBox
            {
                Font = Fuentes.Normal,
                Width = ancho,
                BackColor = Colores.Blanco,
                BorderStyle = BorderStyle.FixedSingle
            };
            return txt;
        }

        // ---- Panel de cabecera azul ----
        public static Panel CrearCabecera(string titulo, string subtitulo = "")
        {
            var panel = new Panel
            {
                BackColor = Colores.AzulOscuro,
                Height = 70,
                Dock = DockStyle.Top
            };

            var lblTitulo = new Label
            {
                Text = titulo,
                Font = Fuentes.Titulo,
                ForeColor = Colores.Blanco,
                AutoSize = true,
                Location = new Point(16, 10)
            };
            panel.Controls.Add(lblTitulo);

            if (!string.IsNullOrEmpty(subtitulo))
            {
                var lblSub = new Label
                {
                    Text = subtitulo,
                    Font = Fuentes.Normal,
                    ForeColor = Color.FromArgb(200, 220, 255),
                    AutoSize = true,
                    Location = new Point(18, 44)
                };
                panel.Controls.Add(lblSub);
            }
            return panel;
        }

        // ---- DataGridView estilo ----
        public static void EstilizarGrid(DataGridView grid)
        {
            grid.BackgroundColor = Colores.Blanco;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Colores.GrisMedio;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.Font = Fuentes.Normal;

            // Cabecera
            grid.ColumnHeadersDefaultCellStyle.BackColor = Colores.AzulOscuro;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Colores.Blanco;
            grid.ColumnHeadersDefaultCellStyle.Font = Fuentes.NormalBold;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeight = 36;

            // Filas
            grid.DefaultCellStyle.BackColor = Colores.Blanco;
            grid.DefaultCellStyle.ForeColor = Colores.Negro;
            grid.DefaultCellStyle.Padding = new Padding(4, 3, 4, 3);
            grid.DefaultCellStyle.SelectionBackColor = Colores.AzulPale;
            grid.DefaultCellStyle.SelectionForeColor = Colores.AzulOscuro;

            // Filas alternas
            grid.AlternatingRowsDefaultCellStyle.BackColor = Colores.GrisClaro;
            grid.RowTemplate.Height = 30;

            grid.EnableHeadersVisualStyles = false;
        }

        // ---- Tarjeta estadística ----
        public static Panel CrearTarjetaStats(string titulo, string valor, Color colorFondo)
        {
            var panel = new Panel
            {
                BackColor = colorFondo,
                Size = new Size(180, 80),
                Padding = new Padding(12)
            };

            var rounded = new Panel
            {
                BackColor = colorFondo,
                Dock = DockStyle.Fill
            };

            var lblTit = new Label
            {
                Text = titulo.ToUpper(),
                Font = Fuentes.Pequeña,
                ForeColor = Colores.GrisTexto,
                AutoSize = true,
                Location = new Point(12, 10)
            };
            var lblVal = new Label
            {
                Text = valor,
                Font = Fuentes.Titulo,
                ForeColor = Colores.AzulOscuro,
                AutoSize = true,
                Location = new Point(12, 28)
            };
            panel.Controls.Add(lblTit);
            panel.Controls.Add(lblVal);
            return panel;
        }

        // ---- Mensajes ----
        public static void MsgExito(string msg) =>
            MessageBox.Show(msg, "✔ Operación Exitosa",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void MsgError(string msg) =>
            MessageBox.Show(msg, "✖ Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);

        public static bool MsgConfirmar(string msg) =>
            MessageBox.Show(msg, "Confirmar acción",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        public static void MsgInfo(string msg) =>
            MessageBox.Show(msg, "ℹ Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

        // ---- Barra de progreso simple ----
        public static ProgressBar CrearProgressBar(int valor, Color color)
        {
            var pb = new ProgressBar
            {
                Minimum = 0,
                Maximum = 100,
                Value = Math.Min(valor, 100),
                Height = 18,
                Style = ProgressBarStyle.Continuous,
                ForeColor = color
            };
            return pb;
        }
    }
}