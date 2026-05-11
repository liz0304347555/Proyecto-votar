// =============================================
// VIEWS - FrmCandidatos SOLO
// Archivo: Views/Forms/FrmCandidatos.cs
// SOLO contiene FrmCandidatos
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
    public class FrmCandidatos : UserControl
    {
        private DataGridView gridCandidatos;
        private ComboBox cmbPlancha;
        private TextBox txtNombre, txtCargo;
        private Button btnGuardar, btnNuevo, btnEliminar;
        private Candidato _seleccionado;
        private readonly CandidatoController _ctrlCan = new CandidatoController();
        private readonly PlanchaController _ctrlPla = new PlanchaController();

        public FrmCandidatos()
        {
            this.BackColor = Colores.GrisClaro;
            Construir();
        }

        private void Construir()
        {
            var cab = UIHelper.CrearCabecera("Candidatos por Plancha",
                                             "Ver y gestionar los integrantes de cada plancha");
            this.Controls.Add(cab);

            var lblFiltro = UIHelper.CrearLabel("Filtrar por plancha:", Fuentes.NormalBold, Colores.GrisTexto);
            lblFiltro.Location = new Point(16, 84);
            this.Controls.Add(lblFiltro);

            cmbPlancha = new ComboBox
            {
                Location = new Point(16, 104),
                Width = 300,
                Font = Fuentes.Grande,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbPlancha.SelectedIndexChanged += (s, e) => CargarGrid();
            this.Controls.Add(cmbPlancha);

            var btnVerTodos = UIHelper.BtnSecundario("Ver Todos", 110);
            btnVerTodos.Location = new Point(330, 100);
            btnVerTodos.Click += (s, e) => { cmbPlancha.SelectedIndex = -1; CargarGrid(); };
            this.Controls.Add(btnVerTodos);

            gridCandidatos = new DataGridView
            {
                Location = new Point(12, 140),
                Size = new Size(530, 340)
            };
            UIHelper.EstilizarGrid(gridCandidatos);
            gridCandidatos.SelectionChanged += Grid_SelectionChanged;
            this.Controls.Add(gridCandidatos);

            var pf = new Panel
            {
                Location = new Point(558, 140),
                Size = new Size(310, 340),
                BackColor = Colores.Blanco
            };

            int y = 16;
            pf.Controls.Add(Lbl("Nombre del Candidato *", ref y));
            txtNombre = TxtF(pf, ref y, 280);

            pf.Controls.Add(Lbl("Cargo *", ref y));
            txtCargo = TxtF(pf, ref y, 280);

            pf.Controls.Add(Lbl("Plancha *", ref y));
            var cmbPlanchaForm = new ComboBox
            {
                Location = new Point(14, y),
                Width = 280,
                Font = Fuentes.Normal,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Name = "cmbPlanchaForm"
            };
            pf.Controls.Add(cmbPlanchaForm);
            y += 30;

            btnGuardar = UIHelper.BtnPrimario("💾 Guardar", 135);
            btnGuardar.Location = new Point(14, y);
            btnGuardar.Click += (s, e) => BtnGuardar_Click(cmbPlanchaForm);
            pf.Controls.Add(btnGuardar);

            btnNuevo = UIHelper.BtnSecundario("➕ Nuevo", 125);
            btnNuevo.Location = new Point(158, y);
            btnNuevo.Click += (s, e) => Limpiar();
            pf.Controls.Add(btnNuevo);
            y += 46;

            btnEliminar = UIHelper.BtnPeligro("🗑 Eliminar Candidato", 280);
            btnEliminar.Location = new Point(14, y);
            btnEliminar.Click += BtnEliminar_Click;
            pf.Controls.Add(btnEliminar);

            this.Controls.Add(pf);
            CargarPlanchasCombo(cmbPlanchaForm);
            CargarPlanchasFiltro();
            CargarGrid();
        }

        private void CargarPlanchasCombo(ComboBox cmb)
        {
            cmb.Items.Clear();
            foreach (var p in _ctrlPla.ObtenerTodas())
                cmb.Items.Add(p);
        }

        private void CargarPlanchasFiltro()
        {
            cmbPlancha.Items.Clear();
            foreach (var p in _ctrlPla.ObtenerTodas())
                cmbPlancha.Items.Add(p);
        }

        private void CargarGrid()
        {
            gridCandidatos.Columns.Clear();
            gridCandidatos.Rows.Clear();
            gridCandidatos.Columns.Add("Nombre", "Nombre");
            gridCandidatos.Columns.Add("Cargo", "Cargo");
            gridCandidatos.Columns.Add("Plancha", "Plancha");

            List<Candidato> lista;
            if (cmbPlancha.SelectedItem is Plancha p)
                lista = _ctrlCan.ObtenerPorPlancha(p.IdPlancha);
            else
                lista = _ctrlCan.ObtenerTodos();

            gridCandidatos.Tag = lista;
            foreach (var c in lista)
                gridCandidatos.Rows.Add(c.Nombre, c.Cargo, c.NombrePlancha);
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            if (gridCandidatos.SelectedRows.Count == 0) return;
            var lista = (List<Candidato>)gridCandidatos.Tag;
            if (lista == null || gridCandidatos.SelectedRows[0].Index >= lista.Count) return;
            _seleccionado = lista[gridCandidatos.SelectedRows[0].Index];
            txtNombre.Text = _seleccionado.Nombre;
            txtCargo.Text = _seleccionado.Cargo;
        }

        private void BtnGuardar_Click(ComboBox cmbPlanchaForm)
        {
            var plancha = cmbPlanchaForm.SelectedItem as Plancha;
            if (plancha == null) { UIHelper.MsgError("Seleccione una plancha."); return; }
            var c = new Candidato
            {
                Nombre = txtNombre.Text.Trim(),
                Cargo = txtCargo.Text.Trim(),
                IdPlancha = plancha.IdPlancha
            };
            var (ok, msg) = _ctrlCan.Guardar(c);
            if (ok) { UIHelper.MsgExito(msg); Limpiar(); CargarGrid(); }
            else UIHelper.MsgError(msg);
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (_seleccionado == null) { UIHelper.MsgError("Seleccione un candidato."); return; }
            if (!UIHelper.MsgConfirmar("¿Eliminar a '" + _seleccionado.Nombre + "'?")) return;
            var (ok, msg) = _ctrlCan.Eliminar(_seleccionado.IdCandidato);
            if (ok) { UIHelper.MsgExito(msg); Limpiar(); CargarGrid(); }
            else UIHelper.MsgError(msg);
        }

        private void Limpiar()
        {
            _seleccionado = null;
            txtNombre.Clear();
            txtCargo.Clear();
        }

        private Label Lbl(string t, ref int y)
        {
            var l = UIHelper.CrearLabel(t, Fuentes.NormalBold, Colores.GrisTexto);
            l.Location = new Point(14, y); y += 18; return l;
        }
        private TextBox TxtF(Panel p, ref int y, int w)
        {
            var t = UIHelper.CrearTextBox(w); t.Location = new Point(14, y);
            p.Controls.Add(t); y += 30; return t;
        }
    }
}