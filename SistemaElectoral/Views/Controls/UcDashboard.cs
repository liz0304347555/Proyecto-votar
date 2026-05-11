// =============================================
// VIEWS - UcDashboard MEJORADO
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
        private Panel _flowCards;
        private DataGridView _gridActivas;
        private Label _lblActualizacion;

        public UcDashboard()
        {
            this.BackColor = Colores.GrisClaro;
            Construir();
        }

        private void Construir()
        {
            // ---- Cabecera ----
            var cab = UIHelper.CrearCabecera(
                "Dashboard",
                "Bienvenido, " + SesionUsuario.Instancia.UsuarioActual.Nombre +
                "   •   " + DateTime.Now.ToString("dddd, dd MMMM yyyy"));
            this.Controls.Add(cab);

            // ---- Sección tarjetas ----
            var lblResumen = new Label
            {
                Text = "Resumen General",
                Font = Fuentes.SubTitulo,
                ForeColor = Colores.AzulOscuro,
                AutoSize = true,
                Location = new Point(16, 82)
            };
            this.Controls.Add(lblResumen);

            _flowCards = new Panel
            {
                Location = new Point(12, 110),
                Size = new Size(920, 96),
                BackColor = Color.Transparent
            };
            this.Controls.Add(_flowCards);

            // ---- Sección votaciones activas ----
            var lblActivas = new Label
            {
                Text = "Votaciones Activas Ahora",
                Font = Fuentes.SubTitulo,
                ForeColor = Colores.AzulOscuro,
                AutoSize = true,
                Location = new Point(16, 220)
            };
            this.Controls.Add(lblActivas);

            var btnRefresh = UIHelper.BtnPrimario("↻  Actualizar", 130);
            btnRefresh.Location = new Point(750, 216);
            btnRefresh.Click += (s, e) => CargarDatos();
            this.Controls.Add(btnRefresh);

            _lblActualizacion = new Label
            {
                Font = Fuentes.Pequeña,
                ForeColor = Colores.GrisMedio,
                AutoSize = true,
                Location = new Point(16, 248)
            };
            this.Controls.Add(_lblActualizacion);

            _gridActivas = new DataGridView
            {
                Location = new Point(12, 268),
                Size = new Size(880, 220),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            UIHelper.EstilizarGrid(_gridActivas);
            this.Controls.Add(_gridActivas);

            CargarDatos();
        }

        private void CargarDatos()
        {
            CargarTarjetas();
            CargarVotacionesActivas();
            _lblActualizacion.Text = "Última actualización: " + DateTime.Now.ToString("HH:mm:ss");
        }

        private void CargarTarjetas()
        {
            _flowCards.Controls.Clear();
            try
            {
                var votaciones = _ctrl.ObtenerTodas();
                int total = votaciones.Count;
                int activas = votaciones.FindAll(v => v.Estado == "Activa").Count;
                int pendientes = votaciones.FindAll(v => v.Estado == "Pendiente").Count;
                int cerradas = votaciones.FindAll(v => v.Estado == "Cerrada").Count;

                AgregarCard("TOTAL VOTACIONES", total.ToString(), Color.FromArgb(227, 242, 253), Colores.AzulMedio, 0);
                AgregarCard("ACTIVAS", activas.ToString(), Color.FromArgb(232, 245, 233), Colores.Verde, 210);
                AgregarCard("PENDIENTES", pendientes.ToString(), Color.FromArgb(255, 243, 224), Colores.Naranja, 420);
                AgregarCard("CERRADAS", cerradas.ToString(), Color.FromArgb(255, 235, 238), Colores.Rojo, 630);
            }
            catch (Exception ex)
            {
                _flowCards.Controls.Add(new Label
                {
                    Text = "Error cargando datos: " + ex.Message,
                    ForeColor = Colores.Rojo,
                    AutoSize = true,
                    Location = new Point(8, 30)
                });
            }
        }

        private void AgregarCard(string titulo, string valor, Color fondo, Color acento, int x)
        {
            var card = new Panel
            {
                Location = new Point(x, 0),
                Size = new Size(195, 90),
                BackColor = Colores.Blanco
            };

            // Barra de acento izquierda
            var barra = new Panel
            {
                Dock = DockStyle.Left,
                Width = 5,
                BackColor = acento
            };
            card.Controls.Add(barra);

            // Fondo suave en el resto
            var inner = new Panel
            {
                Location = new Point(5, 0),
                Size = new Size(190, 90),
                BackColor = fondo
            };
            card.Controls.Add(inner);

            inner.Controls.Add(new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = Colores.GrisTexto,
                AutoSize = true,
                Location = new Point(10, 14)
            });
            inner.Controls.Add(new Label
            {
                Text = valor,
                Font = new Font("Segoe UI", 30f, FontStyle.Bold),
                ForeColor = acento,
                AutoSize = true,
                Location = new Point(8, 34)
            });

            _flowCards.Controls.Add(card);
        }

        private void CargarVotacionesActivas()
        {
            _gridActivas.Columns.Clear();
            _gridActivas.Rows.Clear();

            _gridActivas.Columns.Add(new DataGridViewTextBoxColumn { Name = "Nombre", HeaderText = "Votación", FillWeight = 30 });
            _gridActivas.Columns.Add(new DataGridViewTextBoxColumn { Name = "Padron", HeaderText = "Padrón", FillWeight = 20 });
            _gridActivas.Columns.Add(new DataGridViewTextBoxColumn { Name = "Inicio", HeaderText = "Inicio", FillWeight = 15 });
            _gridActivas.Columns.Add(new DataGridViewTextBoxColumn { Name = "Fin", HeaderText = "Cierre", FillWeight = 15 });
            _gridActivas.Columns.Add(new DataGridViewTextBoxColumn { Name = "Tiempo", HeaderText = "Tiempo Restante", FillWeight = 12 });
            _gridActivas.Columns.Add(new DataGridViewTextBoxColumn { Name = "Estado", HeaderText = "Estado", FillWeight = 8 });

            try
            {
                var activas = _ctrl.ObtenerActivas();
                foreach (var v in activas)
                {
                    var tr = v.TiempoRestante;
                    string tiempo = tr == TimeSpan.Zero
                        ? "CERRADA"
                        : string.Format("{0:D2}h {1:D2}m {2:D2}s", (int)tr.TotalHours, tr.Minutes, tr.Seconds);

                    int idx = _gridActivas.Rows.Add(
                        v.Nombre,
                        v.NombrePadron,
                        v.FechaInicio.ToString("dd/MM/yy HH:mm"),
                        v.FechaFin.ToString("dd/MM/yy HH:mm"),
                        tiempo,
                        v.Estado);

                    _gridActivas.Rows[idx].DefaultCellStyle.ForeColor =
                        v.Estado == "Activa" ? Colores.Verde : Colores.GrisTexto;
                }

                if (activas.Count == 0)
                {
                    _gridActivas.Rows.Add("No hay votaciones activas en este momento", "—", "—", "—", "—", "—");
                    _gridActivas.Rows[0].DefaultCellStyle.ForeColor = Colores.GrisTexto;
                }
            }
            catch (Exception ex)
            {
                _gridActivas.Rows.Add("Error: " + ex.Message, "", "", "", "", "");
            }
        }
    }
}