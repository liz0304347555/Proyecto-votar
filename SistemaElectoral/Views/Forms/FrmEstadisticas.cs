// =============================================
// VIEWS - FrmEstadisticas
// Archivo: Views/Forms/FrmEstadisticas.cs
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
    public partial class FrmEstadisticas : UserControl
    {
        private ComboBox cmbVotacion;
        private Panel panelStats, panelBarras;
        private Label lblParticipacion, lblNulos, lblValidos, lblPadron;
        private Timer timerActualizar;
        private readonly VotacionController _ctrl = new VotacionController();

        public FrmEstadisticas()
        {
            this.BackColor = Colores.GrisClaro;
            Construir();
        }

        private void Construir()
        {
            var cab = UIHelper.CrearCabecera("Estadísticas de Votación",
                                             "Panel en tiempo real — actualización automática");
            this.Controls.Add(cab);

            var lblSel = UIHelper.CrearLabel("Seleccionar votación:", Fuentes.NormalBold, Colores.GrisTexto);
            lblSel.Location = new Point(16, 84);
            this.Controls.Add(lblSel);

            cmbVotacion = new ComboBox
            {
                Location = new Point(16, 104),
                Width = 420,
                Font = Fuentes.Grande,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbVotacion.SelectedIndexChanged += (s, e) => Actualizar();
            this.Controls.Add(cmbVotacion);

            var btnRefresh = UIHelper.BtnPrimario("↻ Actualizar", 120);
            btnRefresh.Location = new Point(450, 100);
            btnRefresh.Click += (s, e) => Actualizar();
            this.Controls.Add(btnRefresh);

            // Panel de tarjetas numéricas
            panelStats = new Panel
            {
                Location = new Point(12, 145),
                Size = new Size(860, 95),
                BackColor = Color.Transparent
            };
            this.Controls.Add(panelStats);

            // Panel de barras
            panelBarras = new Panel
            {
                Location = new Point(12, 250),
                Size = new Size(860, 280),
                BackColor = Colores.Blanco,
                AutoScroll = true
            };
            this.Controls.Add(panelBarras);

            CargarVotaciones();

            // Auto-refresh cada 15 seg
            timerActualizar = new Timer { Interval = 15000 };
            timerActualizar.Tick += (s, e) => Actualizar();
            timerActualizar.Start();
        }

        private void CargarVotaciones()
        {
            cmbVotacion.Items.Clear();
            try
            {
                foreach (var v in _ctrl.ObtenerTodas())
                    cmbVotacion.Items.Add(v);
            }
            catch { }
        }

        private void Actualizar()
        {
            if (!(cmbVotacion.SelectedItem is Votacion vot)) return;

            try
            {
                var (gen, planchas) = _ctrl.ObtenerEstadisticas(vot.IdVotacion);
                MostrarGenerales(gen);
                MostrarBarras(planchas, gen.TotalVotos);
            }
            catch (Exception ex)
            {
                UIHelper.MsgError($"Error al cargar estadísticas: {ex.Message}");
            }
        }

        private void MostrarGenerales(EstadisticaGeneral g)
        {
            panelStats.Controls.Clear();
            int x = 0;

            AgregarStat("PADRÓN ELECTORAL", g.TotalPadron.ToString(), Colores.AzulPale, ref x);
            AgregarStat("VOTOS EMITIDOS", g.TotalVotos.ToString(), Colores.VerdePale, ref x);
            AgregarStat("VOTOS NULOS", g.VotosNulos.ToString(), Colores.RojoPale, ref x);
            AgregarStat("PARTICIPACIÓN", $"{g.PorcentajeParticipacion:F1}%", Colores.NaranjaPale, ref x);
        }

        private void AgregarStat(string titulo, string valor, Color fondo, ref int x)
        {
            var card = new Panel
            {
                Location = new Point(x, 0),
                Size = new Size(200, 88),
                BackColor = Colores.Blanco
            };

            var barra = new Panel
            {
                Dock = DockStyle.Top,
                Height = 4,
                BackColor = fondo == Colores.VerdePale ? Colores.Verde :
                            fondo == Colores.RojoPale ? Colores.Rojo :
                            fondo == Colores.NaranjaPale ? Colores.Naranja :
                            Colores.AzulMedio
            };
            card.Controls.Add(barra);

            card.Controls.Add(new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = Colores.GrisTexto,
                AutoSize = true,
                Location = new Point(12, 16)
            });
            card.Controls.Add(new Label
            {
                Text = valor,
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = Colores.AzulOscuro,
                AutoSize = true,
                Location = new Point(10, 38)
            });
            panelStats.Controls.Add(card);
            x += 215;
        }

        private void MostrarBarras(List<EstadisticaPlancha> planchas, int totalVotos)
        {
            panelBarras.Controls.Clear();
            if (planchas == null || planchas.Count == 0)
            {
                panelBarras.Controls.Add(new Label
                {
                    Text = "Sin votos registrados aún.",
                    Font = Fuentes.Grande,
                    ForeColor = Colores.GrisTexto,
                    Location = new Point(20, 20),
                    AutoSize = true
                });
                return;
            }

            panelBarras.Controls.Add(new Label
            {
                Text = "Distribución de Votos por Plancha",
                Font = Fuentes.NormalBold,
                ForeColor = Colores.AzulOscuro,
                AutoSize = true,
                Location = new Point(12, 10)
            });

            int y = 38;
            Color[] coloresBarra = {
                Colores.AzulOscuro, Colores.Verde, Colores.Naranja,
                Color.FromArgb(123, 31, 162), Color.FromArgb(0, 131, 143),
                Color.FromArgb(198, 40, 40), Color.FromArgb(0, 77, 64)
            };

            for (int i = 0; i < planchas.Count; i++)
            {
                var ep = planchas[i];
                var color = coloresBarra[i % coloresBarra.Length];
                int ancho = (int)(ep.Porcentaje * 5.5m); // escala

                // Nombre plancha
                panelBarras.Controls.Add(new Label
                {
                    Text = ep.NombrePlancha,
                    Font = Fuentes.NormalBold,
                    ForeColor = Colores.Negro,
                    Size = new Size(200, 20),
                    Location = new Point(12, y),
                    TextAlign = ContentAlignment.MiddleLeft
                });

                // Barra
                var barra = new Panel
                {
                    Location = new Point(215, y + 2),
                    Size = new Size(Math.Max(ancho, 4), 18),
                    BackColor = color
                };
                panelBarras.Controls.Add(barra);

                // Votos y porcentaje
                panelBarras.Controls.Add(new Label
                {
                    Text = $"{ep.TotalVotos} votos  ({ep.Porcentaje:F1}%)",
                    Font = Fuentes.Normal,
                    ForeColor = Colores.GrisTexto,
                    AutoSize = true,
                    Location = new Point(220 + Math.Max(ancho, 4) + 8, y + 2)
                });

                y += 32;
            }
        }
    }
}