// =============================================
// VIEWS - FrmVotaciones (Módulo Votar)
// Archivo: Views/Forms/FrmVotaciones.cs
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
    public partial class FrmVotaciones : UserControl
    {
        private ComboBox cmbVotaciones;
        private Panel panelPlanchas;
        private Label lblEstado, lblTiempo;
        private Button btnVotoNulo;
        private Timer timerConteo;
        private Votacion _votacionSeleccionada;
        private int? _planchaSeleccionada;

        private readonly VotacionController _ctrlVot = new VotacionController();
        private readonly VotoController _ctrlVoto = new VotoController();
        private readonly PlanchaController _ctrlPla = new PlanchaController();

        public FrmVotaciones()
        {
            this.BackColor = Colores.GrisClaro;
            Construir();
        }

        private void Construir()
        {
            var cab = UIHelper.CrearCabecera("Panel de Votación", "Seleccione una votación y emita su voto");
            this.Controls.Add(cab);

            // Sección selección
            var lblSel = UIHelper.CrearLabel("Votación disponible:", Fuentes.NormalBold, Colores.GrisTexto);
            lblSel.Location = new Point(16, 84);
            this.Controls.Add(lblSel);

            cmbVotaciones = new ComboBox
            {
                Location = new Point(16, 104),
                Width = 450,
                Font = Fuentes.Grande,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbVotaciones.SelectedIndexChanged += CmbVotaciones_Changed;
            this.Controls.Add(cmbVotaciones);

            lblEstado = new Label
            {
                Font = Fuentes.NormalBold,
                AutoSize = true,
                Location = new Point(490, 108)
            };
            this.Controls.Add(lblEstado);

            lblTiempo = new Label
            {
                Font = new Font("Segoe UI", 9f),
                ForeColor = Colores.GrisTexto,
                AutoSize = true,
                Location = new Point(16, 132)
            };
            this.Controls.Add(lblTiempo);

            // Separador
            var sep = new Label
            {
                Text = "── Planchas disponibles ──  Haga clic para seleccionar",
                Font = Fuentes.Normal,
                ForeColor = Colores.GrisTexto,
                AutoSize = true,
                Location = new Point(16, 158)
            };
            this.Controls.Add(sep);

            // Panel de planchas
            panelPlanchas = new Panel
            {
                Location = new Point(12, 182),
                Size = new Size(860, 310),
                AutoScroll = true,
                BackColor = Color.Transparent
            };
            this.Controls.Add(panelPlanchas);

            // Botones de acción
            btnVotoNulo = UIHelper.BtnSecundario("🚫  Voto Nulo", 140);
            btnVotoNulo.Location = new Point(12, 505);
            btnVotoNulo.Click += (s, e) => EmitirVoto(null, true);
            this.Controls.Add(btnVotoNulo);

            // Cargar votaciones activas
            CargarVotaciones();
            IniciarTimer();
        }

        private void CargarVotaciones()
        {
            cmbVotaciones.Items.Clear();
            try
            {
                var lista = _ctrlVot.ObtenerActivas();
                foreach (var v in lista)
                    cmbVotaciones.Items.Add(v);
                if (lista.Count == 0)
                    lblEstado.Text = "No hay votaciones activas.";
            }
            catch (Exception ex)
            {
                lblEstado.Text = $"Error: {ex.Message}";
            }
        }

        private void CmbVotaciones_Changed(object sender, EventArgs e)
        {
            _votacionSeleccionada = cmbVotaciones.SelectedItem as Votacion;
            _planchaSeleccionada = null;
            if (_votacionSeleccionada == null) return;

            MostrarEstado();
            MostrarPlanchas();
        }

        private void MostrarEstado()
        {
            var v = _votacionSeleccionada;
            var usuario = SesionUsuario.Instancia.UsuarioActual;
            bool yaVoto = _ctrlVoto.YaVoto(usuario.IdUsuario, v.IdVotacion);

            if (yaVoto)
            {
                lblEstado.Text = "✔ Ya votaste en esta votación";
                lblEstado.ForeColor = Colores.Verde;
                btnVotoNulo.Enabled = false;
            }
            else
            {
                lblEstado.Text = "● Votación activa";
                lblEstado.ForeColor = Colores.Verde;
                btnVotoNulo.Enabled = true;
            }
        }

        private void MostrarPlanchas()
        {
            panelPlanchas.Controls.Clear();
            if (_votacionSeleccionada == null) return;

            var planchas = _ctrlPla.ObtenerPorVotacion(_votacionSeleccionada.IdVotacion);
            var usuario = SesionUsuario.Instancia.UsuarioActual;
            bool yaVoto = _ctrlVoto.YaVoto(usuario.IdUsuario, _votacionSeleccionada.IdVotacion);

            int x = 0, y = 0;
            foreach (var p in planchas)
            {
                var card = CrearTarjetaPlancha(p, yaVoto);
                card.Location = new Point(x, y);
                panelPlanchas.Controls.Add(card);
                x += 200;
                if (x + 200 > panelPlanchas.Width) { x = 0; y += 160; }
            }
        }

        private Panel CrearTarjetaPlancha(Plancha p, bool deshabilitado)
        {
            var card = new Panel
            {
                Size = new Size(185, 150),
                BackColor = Colores.Blanco,
                Cursor = deshabilitado ? Cursors.No : Cursors.Hand,
                Tag = p
            };
            card.Paint += (s, e) =>
            {
                bool seleccionada = _planchaSeleccionada == p.IdPlancha;
                var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                using (var pen = new Pen(seleccionada ? Colores.AzulOscuro : Colores.GrisMedio, seleccionada ? 3 : 1))
                    e.Graphics.DrawRectangle(pen, rect);
                if (seleccionada)
                {
                    using (var brush = new SolidBrush(Color.FromArgb(20, Colores.AzulOscuro)))
                        e.Graphics.FillRectangle(brush, rect);
                }
            };

            // Icono grande de plancha
            var lblIcono = new Label
            {
                Text = "🗳",
                Font = new Font("Segoe UI Emoji", 30f),
                AutoSize = true,
                ForeColor = Colores.AzulMedio,
                Location = new Point(65, 14)
            };
            card.Controls.Add(lblIcono);

            var lblNombre = new Label
            {
                Text = p.Nombre,
                Font = Fuentes.NormalBold,
                ForeColor = Colores.AzulOscuro,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(185, 36),
                Location = new Point(0, 80)
            };
            card.Controls.Add(lblNombre);

            var lblDesc = new Label
            {
                Text = p.Descripcion ?? "",
                Font = Fuentes.Pequeña,
                ForeColor = Colores.GrisTexto,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(185, 28),
                Location = new Point(0, 112)
            };
            card.Controls.Add(lblDesc);

            if (!deshabilitado)
            {
                card.Click += (s, e) => SeleccionarPlancha(p.IdPlancha, card);
                foreach (Control c in card.Controls)
                    c.Click += (s, e) => SeleccionarPlancha(p.IdPlancha, card);
            }

            return card;
        }

        private void SeleccionarPlancha(int idPlancha, Panel card)
        {
            _planchaSeleccionada = idPlancha;
            panelPlanchas.Invalidate(true);
            foreach (Control c in panelPlanchas.Controls)
                c.Invalidate();

            if (UIHelper.MsgConfirmar($"¿Confirma su voto por la plancha seleccionada?\n\nEsta acción es irreversible."))
                EmitirVoto(idPlancha, false);
        }

        private void EmitirVoto(int? idPlancha, bool esNulo)
        {
            if (_votacionSeleccionada == null)
            {
                UIHelper.MsgError("Seleccione una votación primero.");
                return;
            }

            var usuario = SesionUsuario.Instancia.UsuarioActual;
            var (ok, msg) = _ctrlVoto.Votar(usuario.IdUsuario, _votacionSeleccionada.IdVotacion, idPlancha, esNulo);

            if (ok)
            {
                UIHelper.MsgExito(msg);
                MostrarEstado();
                MostrarPlanchas();
            }
            else
                UIHelper.MsgError(msg);
        }

        private void IniciarTimer()
        {
            timerConteo = new Timer { Interval = 1000 };
            timerConteo.Tick += (s, e) =>
            {
                if (_votacionSeleccionada != null)
                {
                    var tr = _votacionSeleccionada.TiempoRestante;
                    lblTiempo.Text = tr == TimeSpan.Zero ? "⏰ Votación cerrada"
                        : $"⏱ Tiempo restante: {(int)tr.TotalHours:D2}:{tr.Minutes:D2}:{tr.Seconds:D2}";
                }
            };
            timerConteo.Start();
        }
    }
}