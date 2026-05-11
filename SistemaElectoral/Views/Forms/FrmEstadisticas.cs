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
    public class FrmEstadisticas : UserControl
    {
        private ComboBox cmbVotacion;
        private Panel panelStats, panelBarras, panelGanadora;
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
                                             "Resultados en tiempo real — se actualiza cada 15 segundos");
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

            var btnRefresh = UIHelper.BtnPrimario("↻ Actualizar", 130);
            btnRefresh.Location = new Point(450, 100);
            btnRefresh.Click += (s, e) => Actualizar();
            this.Controls.Add(btnRefresh);

            panelStats = new Panel
            {
                Location = new Point(12, 148),
                Size = new Size(880, 96),
                BackColor = Color.Transparent
            };
            this.Controls.Add(panelStats);

            panelGanadora = new Panel
            {
                Location = new Point(12, 254),
                Size = new Size(880, 60),
                BackColor = Color.FromArgb(255, 248, 196),
                Visible = false
            };
            this.Controls.Add(panelGanadora);

            panelBarras = new Panel
            {
                Location = new Point(12, 324),
                Size = new Size(880, 230),
                BackColor = Colores.Blanco,
                AutoScroll = true
            };
            this.Controls.Add(panelBarras);

            CargarVotaciones();

            timerActualizar = new Timer { Interval = 15000 };
            timerActualizar.Tick += (s, e) => Actualizar();
            timerActualizar.Start();
        }

        private void CargarVotaciones()
        {
            cmbVotacion.Items.Clear();
            try { foreach (var v in _ctrl.ObtenerTodas()) cmbVotacion.Items.Add(v); }
            catch { }
        }

        private void Actualizar()
        {
            if (!(cmbVotacion.SelectedItem is Votacion vot)) return;
            try
            {
                var (gen, planchas) = _ctrl.ObtenerEstadisticas(vot.IdVotacion);
                MostrarGenerales(gen);
                MostrarGanadora(planchas);
                MostrarBarras(planchas, gen.TotalVotos);
            }
            catch (Exception ex)
            {
                UIHelper.MsgError("Error al cargar estadísticas: " + ex.Message);
            }
        }

        private void MostrarGenerales(EstadisticaGeneral g)
        {
            panelStats.Controls.Clear();
            int x = 0;
            AgregarStat("PADRÓN ELECTORAL", g.TotalPadron.ToString(), Colores.AzulMedio, ref x);
            AgregarStat("VOTOS EMITIDOS", g.TotalVotos.ToString(), Colores.Verde, ref x);
            AgregarStat("VOTOS NULOS", g.VotosNulos.ToString(), Colores.Rojo, ref x);
            AgregarStat("PARTICIPACIÓN", g.PorcentajeParticipacion.ToString("F1") + "%", Colores.Naranja, ref x);
        }

        private void AgregarStat(string titulo, string valor, Color acento, ref int x)
        {
            var card = new Panel { Location = new Point(x, 0), Size = new Size(208, 90), BackColor = Colores.Blanco };
            var barra = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = acento };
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
                ForeColor = acento,
                AutoSize = true,
                Location = new Point(10, 40)
            });
            panelStats.Controls.Add(card);
            x += 222;
        }

        private void MostrarGanadora(List<EstadisticaPlancha> planchas)
        {
            panelGanadora.Controls.Clear();
            if (planchas == null || planchas.Count == 0 || planchas[0].TotalVotos == 0)
            {
                panelGanadora.Visible = false;
                return;
            }
            var barra = new Panel { Dock = DockStyle.Left, Width = 6, BackColor = Color.FromArgb(245, 158, 11) };
            panelGanadora.Controls.Add(barra);
            panelGanadora.Controls.Add(new Label
            {
                Text = "🏆  PLANCHA GANADORA:  " + planchas[0].NombrePlancha +
                            "   —   " + planchas[0].TotalVotos + " votos  (" +
                            planchas[0].Porcentaje.ToString("F1") + "%)",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(146, 64, 14),
                AutoSize = true,
                Location = new Point(18, 16)
            });
            panelGanadora.Visible = true;
        }

        private void MostrarBarras(List<EstadisticaPlancha> planchas, int totalVotos)
        {
            panelBarras.Controls.Clear();
            panelBarras.Controls.Add(new Label
            {
                Text = "Distribución de Votos por Plancha",
                Font = Fuentes.NormalBold,
                ForeColor = Colores.AzulOscuro,
                AutoSize = true,
                Location = new Point(14, 10)
            });

            if (planchas == null || planchas.Count == 0)
            {
                panelBarras.Controls.Add(new Label
                {
                    Text = "Sin votos registrados aún — los resultados aparecerán aquí cuando se emitan votos.",
                    Font = Fuentes.Normal,
                    ForeColor = Colores.GrisTexto,
                    AutoSize = true,
                    Location = new Point(14, 38)
                });
                return;
            }

            Color[] colores = {
                Colores.AzulOscuro, Colores.Verde,                Colores.Naranja,
                Color.FromArgb(123, 31, 162), Color.FromArgb(0, 131, 143),
                Color.FromArgb(198, 40,  40), Color.FromArgb(0,  77,  64),
                Color.FromArgb(74,  20, 140), Color.FromArgb(27, 94,  32),
                Color.FromArgb(183, 28,  28)
            };

            int y = 36;
            for (int i = 0; i < planchas.Count; i++)
            {
                var ep = planchas[i];
                var color = colores[i % colores.Length];
                int ancho = totalVotos > 0 ? (int)(ep.Porcentaje * 5.8m) : 0;

                panelBarras.Controls.Add(new Label
                {
                    Text = (i == 0 ? "🏆 " : "    ") + ep.NombrePlancha,
                    Font = i == 0 ? Fuentes.NormalBold : Fuentes.Normal,
                    ForeColor = i == 0 ? Colores.AzulOscuro : Colores.Negro,
                    Size = new Size(210, 20),
                    Location = new Point(10, y),
                    TextAlign = System.Drawing.ContentAlignment.MiddleLeft
                });

                panelBarras.Controls.Add(new Panel
                {
                    Location = new Point(222, y + 2),
                    Size = new Size(Math.Max(ancho, 4), 18),
                    BackColor = color
                });

                panelBarras.Controls.Add(new Label
                {
                    Text = ep.TotalVotos + " votos  (" + ep.Porcentaje.ToString("F1") + "%)",
                    Font = Fuentes.Normal,
                    ForeColor = Colores.GrisTexto,
                    AutoSize = true,
                    Location = new Point(228 + Math.Max(ancho, 4), y + 2)
                });

                y += 32;
            }
        }
    }
}