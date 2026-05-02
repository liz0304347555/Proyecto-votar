// =============================================
// VIEWS - UcDashboard (UserControl)
// Archivo: Views/Controls/UcDashboard.cs
// =============================================

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SistemaElectoral.Controllers;
using SistemaElectoral.Helpers;
using SistemaElectoral.Models;

namespace SistemaElectoral.Views.Forms
{
    public class UcDashboard : UserControl
    {
        private readonly VotacionController _ctrl = new VotacionController();
        private FlowLayoutPanel _flowCards;

        public UcDashboard()
        {
            this.BackColor = Colores.GrisClaro;
            this.Padding = new Padding(0);
            Construir();
        }

        private void Construir()
        {
            // Cabecera
            var cab = UIHelper.CrearCabecera(
                "Dashboard",
                $"Bienvenido, {SesionUsuario.Instancia.UsuarioActual.Nombre}  •  {DateTime.Now:dddd, dd MMMM yyyy}");
            this.Controls.Add(cab);

            // Subtítulo sección
            var lblSec = new Label
            {
                Text = "Resumen del Sistema",
                Font = Fuentes.SubTitulo,
                ForeColor = Colores.AzulOscuro,
                AutoSize = true,
                Location = new Point(16, 82)
            };
            this.Controls.Add(lblSec);

            // Tarjetas de resumen
            _flowCards = new FlowLayoutPanel
            {
                Location = new Point(12, 115),
                Size = new Size(900, 100),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };
            this.Controls.Add(_flowCards);

            CargarTarjetas();

            // Sección votaciones activas
            var lblActivas = new Label
            {
                Text = "Votaciones Activas",
                Font = Fuentes.SubTitulo,
                ForeColor = Colores.AzulOscuro,
                AutoSize = true,
                Location = new Point(16, 230)
            };
            this.Controls.Add(lblActivas);

            var gridActivas = new DataGridView
            {
                Location = new Point(12, 260),
                Size = new Size(860, 200),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            UIHelper.EstilizarGrid(gridActivas);
            this.Controls.Add(gridActivas);
            CargarVotacionesActivas(gridActivas);
        }

        private void CargarTarjetas()
        {
            _flowCards.Controls.Clear();
            try
            {
                var votaciones = _ctrl.ObtenerTodas();
                int total = votaciones.Count;
                int activas = votaciones.FindAll(v => v.Estado == "Activa").Count;
                int cerradas = votaciones.FindAll(v => v.Estado == "Cerrada").Count;
                int pendientes = votaciones.FindAll(v => v.Estado == "Pendiente").Count;

                AgregarCard("TOTAL VOTACIONES", total.ToString(), Colores.AzulPale);
                AgregarCard("ACTIVAS", activas.ToString(), Colores.VerdePale);
                AgregarCard("PENDIENTES", pendientes.ToString(), Colores.NaranjaPale);
                AgregarCard("CERRADAS", cerradas.ToString(), Colores.RojoPale);
            }
            catch { AgregarCard("SIN DATOS", "—", Colores.GrisClaro); }
        }

        private void AgregarCard(string titulo, string valor, Color fondo)
        {
            var card = new Panel
            {
                Size = new Size(190, 88),
                BackColor = Colores.Blanco,
                Margin = new Padding(0, 0, 14, 0),
                Cursor = Cursors.Default
            };

            // Barra de color izquierda
            var barra = new Panel
            {
                Dock = DockStyle.Left,
                Width = 6,
                BackColor = fondo == Colores.VerdePale ? Colores.Verde :
                            fondo == Colores.NaranjaPale ? Colores.Naranja :
                            fondo == Colores.RojoPale ? Colores.Rojo :
                            Colores.AzulMedio
            };
            card.Controls.Add(barra);

            var lblTit = new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = Colores.GrisTexto,
                AutoSize = true,
                Location = new Point(18, 14)
            };
            card.Controls.Add(lblTit);

            var lblVal = new Label
            {
                Text = valor,
                Font = new Font("Segoe UI", 28f, FontStyle.Bold),
                ForeColor = Colores.AzulOscuro,
                AutoSize = true,
                Location = new Point(16, 32)
            };
            card.Controls.Add(lblVal);
            _flowCards.Controls.Add(card);
        }

        private void CargarVotacionesActivas(DataGridView grid)
        {
            try
            {
                var activas = _ctrl.ObtenerActivas();
                grid.Columns.Clear();
                grid.Columns.Add("Nombre", "Votación");
                grid.Columns.Add("Padron", "Padrón");
                grid.Columns.Add("Inicio", "Inicio");
                grid.Columns.Add("Fin", "Cierre");
                grid.Columns.Add("Tiempo", "Tiempo Restante");
                grid.Rows.Clear();

                foreach (var v in activas)
                {
                    var tr = v.TiempoRestante;
                    string tiempo = tr == TimeSpan.Zero ? "CERRADA"
                        : $"{(int)tr.TotalHours:D2}h {tr.Minutes:D2}m {tr.Seconds:D2}s";

                    grid.Rows.Add(
                        v.Nombre,
                        v.NombrePadron,
                        v.FechaInicio.ToString("dd/MM/yyyy HH:mm"),
                        v.FechaFin.ToString("dd/MM/yyyy HH:mm"),
                        tiempo);
                }

                if (activas.Count == 0)
                    grid.Rows.Add("No hay votaciones activas", "—", "—", "—", "—");
            }
            catch (Exception ex)
            {
                grid.Rows.Add($"Error: {ex.Message}", "", "", "", "");
            }
        }
    }
}