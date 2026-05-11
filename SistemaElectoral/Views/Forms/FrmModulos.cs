// =============================================
// VIEWS - Módulos CRUD (versión limpia)
// Archivo: Views/Forms/FrmModulos.cs
// CONTIENE: Planchas, Usuarios, GestionVotaciones, Padron, Reportes
// NO contiene: FrmEstadisticas (está en FrmCandidatos.cs)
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
    // ===================================================
    // MÓDULO PLANCHAS
    // ===================================================
    public class FrmPlanchas : UserControl
    {
        private DataGridView grid;
        private TextBox txtNombre, txtDescripcion;
        private Button btnGuardar, btnNuevo, btnEliminar;
        private Plancha _seleccionada;
        private readonly PlanchaController _ctrlPla = new PlanchaController();
        private readonly CandidatoController _ctrlCan = new CandidatoController();

        public FrmPlanchas()
        {
            this.BackColor = Colores.GrisClaro;
            Construir();
        }

        private void Construir()
        {
            var cab = UIHelper.CrearCabecera("Planchas Electorales", "Gestión de partidos y candidatos");
            this.Controls.Add(cab);

            grid = new DataGridView { Location = new Point(12, 82), Size = new Size(540, 380) };
            UIHelper.EstilizarGrid(grid);
            grid.SelectionChanged += Grid_SelectionChanged;
            this.Controls.Add(grid);

            var panelForm = new Panel
            {
                Location = new Point(568, 82),
                Size = new Size(300, 380),
                BackColor = Colores.Blanco
            };

            int y = 14;
            panelForm.Controls.Add(Lbl("Nombre de la Plancha *", ref y));
            txtNombre = TxtBox(panelForm, ref y, 270);

            panelForm.Controls.Add(Lbl("Descripción", ref y));
            txtDescripcion = new TextBox
            {
                Location = new Point(14, y),
                Size = new Size(270, 60),
                Font = Fuentes.Normal,
                Multiline = true,
                BorderStyle = BorderStyle.FixedSingle
            };
            panelForm.Controls.Add(txtDescripcion);
            y += 68;

            btnGuardar = UIHelper.BtnPrimario("💾 Guardar", 130);
            btnGuardar.Location = new Point(14, y);
            btnGuardar.Click += BtnGuardar_Click;
            panelForm.Controls.Add(btnGuardar);

            btnNuevo = UIHelper.BtnSecundario("➕ Nuevo", 120);
            btnNuevo.Location = new Point(155, y);
            btnNuevo.Click += (s, e) => LimpiarFormulario();
            panelForm.Controls.Add(btnNuevo);
            y += 48;

            btnEliminar = UIHelper.BtnPeligro("🗑 Eliminar", 275);
            btnEliminar.Location = new Point(14, y);
            btnEliminar.Click += BtnEliminar_Click;
            panelForm.Controls.Add(btnEliminar);

            this.Controls.Add(panelForm);
            CargarGrid();
        }

        private void CargarGrid()
        {
            grid.DataSource = null;
            grid.Rows.Clear();
            grid.Columns.Clear();
            grid.Columns.Add("Nombre", "Plancha");
            grid.Columns.Add("Descripcion", "Descripción");
            grid.Columns.Add("Estado", "Estado");

            var src = _ctrlPla.ObtenerTodas();
            grid.Tag = src;
            foreach (var p in src)
                grid.Rows.Add(p.Nombre, p.Descripcion, p.Activa ? "Activa" : "Inactiva");
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0) return;
            var planchas = (List<Plancha>)grid.Tag;
            if (planchas == null || grid.SelectedRows[0].Index >= planchas.Count) return;
            _seleccionada = planchas[grid.SelectedRows[0].Index];
            txtNombre.Text = _seleccionada.Nombre;
            txtDescripcion.Text = _seleccionada.Descripcion;
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            var p = new Plancha
            {
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                Activa = true
            };
            bool esNueva = _seleccionada == null;
            if (!esNueva) p.IdPlancha = _seleccionada.IdPlancha;

            var (ok, msg) = _ctrlPla.Guardar(p, esNueva);
            if (ok) { UIHelper.MsgExito(msg); LimpiarFormulario(); CargarGrid(); }
            else UIHelper.MsgError(msg);
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (_seleccionada == null) { UIHelper.MsgError("Seleccione una plancha."); return; }
            if (!UIHelper.MsgConfirmar("¿Desactivar la plancha '" + _seleccionada.Nombre + "'?")) return;
            var (ok, msg) = _ctrlPla.Eliminar(_seleccionada.IdPlancha);
            if (ok) { UIHelper.MsgExito(msg); LimpiarFormulario(); CargarGrid(); }
            else UIHelper.MsgError(msg);
        }

        private void LimpiarFormulario()
        {
            _seleccionada = null;
            txtNombre.Clear();
            txtDescripcion.Clear();
        }

        private Label Lbl(string t, ref int y)
        {
            var l = UIHelper.CrearLabel(t, Fuentes.NormalBold, Colores.GrisTexto);
            l.Location = new Point(14, y); y += 18; return l;
        }
        private TextBox TxtBox(Panel p, ref int y, int w)
        {
            var t = UIHelper.CrearTextBox(w); t.Location = new Point(14, y);
            p.Controls.Add(t); y += 30; return t;
        }
    }

    // ===================================================
    // MÓDULO USUARIOS
    // ===================================================
    public class FrmUsuarios : UserControl
    {
        private DataGridView grid;
        private TextBox txtNombre, txtMatricula, txtCurso, txtSeccion, txtUsuario, txtPassword;
        private ComboBox cmbRol;
        private Button btnGuardar, btnNuevo, btnEliminar;
        private Usuario _seleccionado;
        private readonly UsuarioController _ctrl = new UsuarioController();

        public FrmUsuarios()
        {
            this.BackColor = Colores.GrisClaro;
            Construir();
        }

        private void Construir()
        {
            var cab = UIHelper.CrearCabecera("Registro de Usuarios", "Administrar participantes y administradores");
            this.Controls.Add(cab);

            grid = new DataGridView { Location = new Point(12, 82), Size = new Size(530, 400) };
            UIHelper.EstilizarGrid(grid);
            grid.SelectionChanged += Grid_SelectionChanged;
            this.Controls.Add(grid);

            var pf = new Panel
            {
                Location = new Point(556, 82),
                Size = new Size(320, 400),
                BackColor = Colores.Blanco
            };

            int y = 14;
            pf.Controls.Add(LblF("Nombre Completo *", ref y));
            txtNombre = TxtF(pf, ref y, 290);
            pf.Controls.Add(LblF("Matrícula *", ref y));
            txtMatricula = TxtF(pf, ref y, 290);
            pf.Controls.Add(LblF("Curso", ref y));
            txtCurso = TxtF(pf, ref y, 135);
            pf.Controls.Add(LblF("Sección", ref y));
            txtSeccion = TxtF(pf, ref y, 135);
            pf.Controls.Add(LblF("Usuario *", ref y));
            txtUsuario = TxtF(pf, ref y, 290);
            pf.Controls.Add(LblF("Contraseña *", ref y));
            txtPassword = TxtF(pf, ref y, 290);
            txtPassword.PasswordChar = '●';
            pf.Controls.Add(LblF("Rol *", ref y));

            cmbRol = new ComboBox
            {
                Location = new Point(14, y),
                Width = 290,
                Font = Fuentes.Normal,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbRol.Items.AddRange(new[] { "Estudiante", "Profesor", "Admin" });
            pf.Controls.Add(cmbRol);
            y += 28;

            btnGuardar = UIHelper.BtnPrimario("💾 Guardar", 135);
            btnGuardar.Location = new Point(14, y);
            btnGuardar.Click += BtnGuardar_Click;
            pf.Controls.Add(btnGuardar);

            btnNuevo = UIHelper.BtnSecundario("➕ Nuevo", 130);
            btnNuevo.Location = new Point(158, y);
            btnNuevo.Click += (s, e) => Limpiar();
            pf.Controls.Add(btnNuevo);
            y += 46;

            btnEliminar = UIHelper.BtnPeligro("🗑 Desactivar Usuario", 290);
            btnEliminar.Location = new Point(14, y);
            btnEliminar.Click += BtnEliminar_Click;
            pf.Controls.Add(btnEliminar);

            this.Controls.Add(pf);
            CargarGrid();
        }

        private void CargarGrid()
        {
            grid.DataSource = null;
            grid.Columns.Clear();
            grid.Columns.Add("Nombre", "Nombre");
            grid.Columns.Add("Matricula", "Matrícula");
            grid.Columns.Add("Curso", "Curso");
            grid.Columns.Add("Seccion", "Sección");
            grid.Columns.Add("Rol", "Rol");
            grid.Columns.Add("Estado", "Estado");

            var lista = _ctrl.ObtenerTodos();
            grid.Tag = lista;
            foreach (var u in lista)
                grid.Rows.Add(u.Nombre, u.Matricula, u.Curso, u.Seccion, u.Rol,
                              u.Activo ? "Activo" : "Inactivo");
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0) return;
            var lista = (List<Usuario>)grid.Tag;
            if (lista == null || grid.SelectedRows[0].Index >= lista.Count) return;
            _seleccionado = lista[grid.SelectedRows[0].Index];
            txtNombre.Text = _seleccionado.Nombre;
            txtMatricula.Text = _seleccionado.Matricula;
            txtCurso.Text = _seleccionado.Curso;
            txtSeccion.Text = _seleccionado.Seccion;
            txtUsuario.Text = _seleccionado.NombreUsuario;
            txtPassword.Clear();
            cmbRol.SelectedItem = _seleccionado.Rol;
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            var u = new Usuario
            {
                Nombre = txtNombre.Text.Trim(),
                Matricula = txtMatricula.Text.Trim(),
                Curso = txtCurso.Text.Trim(),
                Seccion = txtSeccion.Text.Trim(),
                NombreUsuario = txtUsuario.Text.Trim(),
                Password = txtPassword.Text.Trim(),
                Rol = cmbRol.SelectedItem?.ToString(),
                Activo = true
            };

            if (_seleccionado != null) u.IdUsuario = _seleccionado.IdUsuario;

            var (ok, msg) = _seleccionado == null
                ? _ctrl.Registrar(u)
                : _ctrl.Actualizar(u);

            if (ok) { UIHelper.MsgExito(msg); Limpiar(); CargarGrid(); }
            else UIHelper.MsgError(msg);
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (_seleccionado == null) { UIHelper.MsgError("Seleccione un usuario."); return; }
            if (!UIHelper.MsgConfirmar("¿Desactivar al usuario '" + _seleccionado.Nombre + "'?")) return;
            var (ok, msg) = _ctrl.Eliminar(_seleccionado.IdUsuario);
            if (ok) { UIHelper.MsgExito(msg); Limpiar(); CargarGrid(); }
            else UIHelper.MsgError(msg);
        }

        private void Limpiar()
        {
            _seleccionado = null;
            txtNombre.Clear(); txtMatricula.Clear(); txtCurso.Clear();
            txtSeccion.Clear(); txtUsuario.Clear(); txtPassword.Clear();
            cmbRol.SelectedIndex = -1;
        }

        private Label LblF(string t, ref int y)
        {
            var l = UIHelper.CrearLabel(t, Fuentes.NormalBold, Colores.GrisTexto);
            l.Location = new Point(14, y); y += 17; return l;
        }
        private TextBox TxtF(Panel p, ref int y, int w)
        {
            var t = UIHelper.CrearTextBox(w); t.Location = new Point(14, y);
            p.Controls.Add(t); y += 28; return t;
        }
    }

    // ===================================================
    // MÓDULO GESTIÓN VOTACIONES
    // ===================================================
    public class FrmGestionVotaciones : UserControl
    {
        private DataGridView grid;
        private TextBox txtNombre;
        private DateTimePicker dtpInicio, dtpFin;
        private ComboBox cmbPadron, cmbEstado;
        private Button btnGuardar, btnNuevo;
        private readonly VotacionController _ctrl = new VotacionController();
        private readonly PadronController _ctrlPad = new PadronController();

        public FrmGestionVotaciones()
        {
            this.BackColor = Colores.GrisClaro;
            Construir();
        }

        private void Construir()
        {
            var cab = UIHelper.CrearCabecera("Gestión de Votaciones", "Crear y administrar procesos electorales");
            this.Controls.Add(cab);

            grid = new DataGridView { Location = new Point(12, 82), Size = new Size(530, 380) };
            UIHelper.EstilizarGrid(grid);
            this.Controls.Add(grid);

            var pf = new Panel
            {
                Location = new Point(556, 82),
                Size = new Size(320, 380),
                BackColor = Colores.Blanco
            };

            int y = 14;
            pf.Controls.Add(Lbl("Nombre de la Votación *", ref y));
            txtNombre = TxtF(pf, ref y, 290);

            pf.Controls.Add(Lbl("Fecha y Hora de Inicio *", ref y));
            dtpInicio = new DateTimePicker
            {
                Location = new Point(14, y),
                Width = 290,
                Font = Fuentes.Normal,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy  HH:mm"
            };
            pf.Controls.Add(dtpInicio); y += 30;

            pf.Controls.Add(Lbl("Fecha y Hora de Cierre *", ref y));
            dtpFin = new DateTimePicker
            {
                Location = new Point(14, y),
                Width = 290,
                Font = Fuentes.Normal,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy  HH:mm"
            };
            pf.Controls.Add(dtpFin); y += 30;

            pf.Controls.Add(Lbl("Padrón Electoral *", ref y));
            cmbPadron = new ComboBox
            {
                Location = new Point(14, y),
                Width = 290,
                Font = Fuentes.Normal,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            pf.Controls.Add(cmbPadron); y += 30;

            pf.Controls.Add(Lbl("Estado", ref y));
            cmbEstado = new ComboBox
            {
                Location = new Point(14, y),
                Width = 290,
                Font = Fuentes.Normal,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbEstado.Items.AddRange(new[] { "Pendiente", "Activa", "Cerrada" });
            cmbEstado.SelectedIndex = 0;
            pf.Controls.Add(cmbEstado); y += 30;

            btnGuardar = UIHelper.BtnPrimario("💾 Guardar", 140);
            btnGuardar.Location = new Point(14, y);
            btnGuardar.Click += BtnGuardar_Click;
            pf.Controls.Add(btnGuardar);

            btnNuevo = UIHelper.BtnSecundario("➕ Nuevo", 130);
            btnNuevo.Location = new Point(160, y);
            btnNuevo.Click += (s, e) => LimpiarForm();
            pf.Controls.Add(btnNuevo);

            this.Controls.Add(pf);
            CargarPadrones();
            CargarGrid();
        }

        private void CargarPadrones()
        {
            cmbPadron.Items.Clear();
            foreach (var p in _ctrlPad.ObtenerTodos())
                cmbPadron.Items.Add(p);
        }

        private void CargarGrid()
        {
            grid.Columns.Clear();
            grid.Columns.Add("Nombre", "Votación");
            grid.Columns.Add("Padron", "Padrón");
            grid.Columns.Add("Inicio", "Inicio");
            grid.Columns.Add("Fin", "Cierre");
            grid.Columns.Add("Estado", "Estado");
            grid.Rows.Clear();

            foreach (var v in _ctrl.ObtenerTodas())
            {
                int idx = grid.Rows.Add(
                    v.Nombre, v.NombrePadron,
                    v.FechaInicio.ToString("dd/MM/yy HH:mm"),
                    v.FechaFin.ToString("dd/MM/yy HH:mm"),
                    v.Estado);

                var row = grid.Rows[idx];
                if (v.Estado == "Activa") row.DefaultCellStyle.ForeColor = Colores.Verde;
                if (v.Estado == "Cerrada") row.DefaultCellStyle.ForeColor = Colores.Rojo;
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            var padron = cmbPadron.SelectedItem as Padron;
            if (padron == null) { UIHelper.MsgError("Seleccione un padrón."); return; }

            var v = new Votacion
            {
                Nombre = txtNombre.Text.Trim(),
                FechaInicio = dtpInicio.Value,
                FechaFin = dtpFin.Value,
                IdPadron = padron.IdPadron,
                Estado = cmbEstado.SelectedItem?.ToString() ?? "Pendiente"
            };
            var (ok, msg) = _ctrl.Crear(v);
            if (ok) { UIHelper.MsgExito(msg); LimpiarForm(); CargarGrid(); }
            else UIHelper.MsgError(msg);
        }

        private void LimpiarForm()
        {
            txtNombre.Clear();
            cmbPadron.SelectedIndex = -1;
            cmbEstado.SelectedIndex = 0;
        }

        private Label Lbl(string t, ref int y)
        {
            var l = UIHelper.CrearLabel(t, Fuentes.NormalBold, Colores.GrisTexto);
            l.Location = new Point(14, y); y += 17; return l;
        }
        private TextBox TxtF(Panel p, ref int y, int w)
        {
            var t = UIHelper.CrearTextBox(w); t.Location = new Point(14, y);
            p.Controls.Add(t); y += 28; return t;
        }
    }

    // ===================================================
    // MÓDULO PADRÓN
    // ===================================================
    public class FrmPadron : UserControl
    {
        private DataGridView grid;
        private TextBox txtNombre, txtDesc;
        private Button btnGuardar, btnNuevo, btnEliminar;
        private Padron _sel;
        private readonly PadronController _ctrl = new PadronController();

        public FrmPadron()
        {
            this.BackColor = Colores.GrisClaro;
            Construir();
        }

        private void Construir()
        {
            var cab = UIHelper.CrearCabecera("Padrón Electoral", "Gestión de padrones y grupos de votantes");
            this.Controls.Add(cab);

            grid = new DataGridView { Location = new Point(12, 82), Size = new Size(540, 360) };
            UIHelper.EstilizarGrid(grid);
            grid.SelectionChanged += (s, e) =>
            {
                if (grid.SelectedRows.Count == 0) return;
                var lista = (List<Padron>)grid.Tag;
                if (lista == null || grid.SelectedRows[0].Index >= lista.Count) return;
                _sel = lista[grid.SelectedRows[0].Index];
                txtNombre.Text = _sel.Nombre;
                txtDesc.Text = _sel.Descripcion;
            };
            this.Controls.Add(grid);

            var pf = new Panel
            {
                Location = new Point(568, 82),
                Size = new Size(300, 360),
                BackColor = Colores.Blanco
            };
            int y = 14;

            pf.Controls.Add(LblF("Nombre del Padrón *", ref y));
            txtNombre = TxtF(pf, ref y, 270);
            pf.Controls.Add(LblF("Descripción", ref y));
            txtDesc = new TextBox
            {
                Location = new Point(14, y),
                Size = new Size(270, 55),
                Multiline = true,
                Font = Fuentes.Normal,
                BorderStyle = BorderStyle.FixedSingle
            };
            pf.Controls.Add(txtDesc); y += 62;

            btnGuardar = UIHelper.BtnPrimario("💾 Guardar", 130);
            btnGuardar.Location = new Point(14, y);
            btnGuardar.Click += BtnGuardar_Click;
            pf.Controls.Add(btnGuardar);

            btnNuevo = UIHelper.BtnSecundario("➕ Nuevo", 120);
            btnNuevo.Location = new Point(152, y);
            btnNuevo.Click += (s, e) => { _sel = null; txtNombre.Clear(); txtDesc.Clear(); };
            pf.Controls.Add(btnNuevo); y += 46;

            btnEliminar = UIHelper.BtnPeligro("🗑 Eliminar Padrón", 270);
            btnEliminar.Location = new Point(14, y);
            btnEliminar.Click += BtnEliminar_Click;
            pf.Controls.Add(btnEliminar);

            this.Controls.Add(pf);
            CargarGrid();
        }

        private void CargarGrid()
        {
            grid.Columns.Clear();
            grid.Columns.Add("Nombre", "Nombre");
            grid.Columns.Add("Desc", "Descripción");
            grid.Rows.Clear();
            var lista = _ctrl.ObtenerTodos();
            grid.Tag = lista;
            foreach (var p in lista)
                grid.Rows.Add(p.Nombre, p.Descripcion);
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            var p = new Padron { Nombre = txtNombre.Text.Trim(), Descripcion = txtDesc.Text.Trim() };
            bool esNuevo = _sel == null;
            if (!esNuevo) p.IdPadron = _sel.IdPadron;
            var (ok, msg) = _ctrl.Guardar(p, esNuevo);
            if (ok) { UIHelper.MsgExito(msg); _sel = null; txtNombre.Clear(); txtDesc.Clear(); CargarGrid(); }
            else UIHelper.MsgError(msg);
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (_sel == null) { UIHelper.MsgError("Seleccione un padrón."); return; }
            if (!UIHelper.MsgConfirmar("¿Eliminar '" + _sel.Nombre + "'?")) return;
            var (ok, msg) = _ctrl.Eliminar(_sel.IdPadron);
            if (ok) { UIHelper.MsgExito(msg); _sel = null; txtNombre.Clear(); txtDesc.Clear(); CargarGrid(); }
            else UIHelper.MsgError(msg);
        }

        private Label LblF(string t, ref int y)
        {
            var l = UIHelper.CrearLabel(t, Fuentes.NormalBold, Colores.GrisTexto);
            l.Location = new Point(14, y); y += 17; return l;
        }
        private TextBox TxtF(Panel p, ref int y, int w)
        {
            var t = UIHelper.CrearTextBox(w); t.Location = new Point(14, y);
            p.Controls.Add(t); y += 28; return t;
        }
    }

    // ===================================================
    // MÓDULO REPORTES
    // ===================================================
    public class FrmReportes : UserControl
    {
        private DataGridView gridReporte;
        private ComboBox cmbTipoReporte, cmbVotacion;
        private readonly VotacionController _ctrl = new VotacionController();

        public FrmReportes()
        {
            this.BackColor = Colores.GrisClaro;
            Construir();
        }

        private void Construir()
        {
            var cab = UIHelper.CrearCabecera("Reportes del Sistema", "Consultar resultados y estadísticas");
            this.Controls.Add(cab);

            var lblTipo = UIHelper.CrearLabel("Tipo de Reporte:", Fuentes.NormalBold, Colores.GrisTexto);
            lblTipo.Location = new Point(16, 84);
            this.Controls.Add(lblTipo);

            cmbTipoReporte = new ComboBox
            {
                Location = new Point(16, 104),
                Width = 300,
                Font = Fuentes.Grande,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbTipoReporte.Items.AddRange(new[] {
                "Reporte General de Votos",
                "Plancha Ganadora por Votación",
                "Listado de Votaciones"
            });
            cmbTipoReporte.SelectedIndex = 0;
            this.Controls.Add(cmbTipoReporte);

            cmbVotacion = new ComboBox
            {
                Location = new Point(330, 104),
                Width = 300,
                Font = Fuentes.Normal,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            this.Controls.Add(cmbVotacion);
            CargarVotaciones();

            var btnGenerar = UIHelper.BtnPrimario("📊 Generar Reporte", 180);
            btnGenerar.Location = new Point(650, 100);
            btnGenerar.Click += BtnGenerar_Click;
            this.Controls.Add(btnGenerar);

            gridReporte = new DataGridView
            {
                Location = new Point(12, 150),
                Size = new Size(860, 380),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            UIHelper.EstilizarGrid(gridReporte);
            this.Controls.Add(gridReporte);
        }

        private void CargarVotaciones()
        {
            cmbVotacion.Items.Clear();
            cmbVotacion.Items.Add("— Todas —");
            foreach (var v in _ctrl.ObtenerTodas())
                cmbVotacion.Items.Add(v);
            cmbVotacion.SelectedIndex = 0;
        }

        private void BtnGenerar_Click(object sender, EventArgs e)
        {
            gridReporte.DataSource = null;
            gridReporte.Columns.Clear();
            gridReporte.Rows.Clear();

            try
            {
                int tipo = cmbTipoReporte.SelectedIndex;
                if (tipo == 0 || tipo == 2)
                {
                    gridReporte.DataSource = _ctrl.ObtenerReporteGeneral();
                }
                else if (tipo == 1)
                {
                    var vot = cmbVotacion.SelectedItem as Votacion;
                    if (vot == null) { UIHelper.MsgError("Seleccione una votación específica."); return; }

                    var (gen, planchas) = _ctrl.ObtenerEstadisticas(vot.IdVotacion);
                    gridReporte.Columns.Add("Pos", "Posición");
                    gridReporte.Columns.Add("Plancha", "Plancha");
                    gridReporte.Columns.Add("Votos", "Votos");
                    gridReporte.Columns.Add("Pct", "Porcentaje");

                    for (int i = 0; i < planchas.Count; i++)
                    {
                        var ep = planchas[i];
                        int idx = gridReporte.Rows.Add(
                            "#" + (i + 1),
                            ep.NombrePlancha,
                            ep.TotalVotos,
                            ep.Porcentaje.ToString("F1") + "%");

                        if (i == 0)
                        {
                            gridReporte.Rows[idx].DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 196);
                            gridReporte.Rows[idx].DefaultCellStyle.Font = Fuentes.NormalBold;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UIHelper.MsgError("Error generando reporte: " + ex.Message);
            }
        }
    }
}