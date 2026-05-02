// =============================================
// CONTROLLERS - Lógica de Negocio
// Archivo: Controllers/Controllers.cs
// =============================================

using System;
using System.Collections.Generic;
using System.Data;
using SistemaElectoral.DAL;
using SistemaElectoral.Models;

namespace SistemaElectoral.Controllers
{
    public class UsuarioController
    {
        private readonly UsuarioRepositorio _repo = new UsuarioRepositorio();

        public Usuario Login(string usuario, string password)
        {
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Usuario y contraseña son requeridos.");
            return _repo.Login(usuario, password);
        }

        public List<Usuario> ObtenerTodos() => _repo.ObtenerTodos();

        public (bool ok, string mensaje) Registrar(Usuario u)
        {
            if (string.IsNullOrWhiteSpace(u.Nombre)) return (false, "El nombre es requerido.");
            if (string.IsNullOrWhiteSpace(u.Matricula)) return (false, "La matrícula es requerida.");
            if (string.IsNullOrWhiteSpace(u.NombreUsuario)) return (false, "El usuario es requerido.");
            if (string.IsNullOrWhiteSpace(u.Password)) return (false, "La contraseña es requerida.");
            if (string.IsNullOrWhiteSpace(u.Rol)) return (false, "El rol es requerido.");
            try { return (_repo.Insertar(u), "Usuario registrado correctamente."); }
            catch (Exception ex) { return (false, $"Error: {ex.Message}"); }
        }

        public (bool ok, string mensaje) Actualizar(Usuario u)
        {
            try { return (_repo.Actualizar(u), "Usuario actualizado correctamente."); }
            catch (Exception ex) { return (false, $"Error: {ex.Message}"); }
        }

        public (bool ok, string mensaje) Eliminar(int id)
        {
            try { return (_repo.Eliminar(id), "Usuario desactivado."); }
            catch (Exception ex) { return (false, $"Error: {ex.Message}"); }
        }

        public (bool ok, string mensaje) CambiarPassword(int id, string actual, string nueva, string confirmacion)
        {
            if (nueva != confirmacion) return (false, "Las contraseñas no coinciden.");
            if (nueva.Length < 4) return (false, "La contraseña debe tener al menos 4 caracteres.");
            return (_repo.CambiarPassword(id, nueva), "Contraseña actualizada.");
        }
    }

    public class PlanchaController
    {
        private readonly PlanchaRepositorio _repo = new PlanchaRepositorio();

        public List<Plancha> ObtenerTodas() => _repo.ObtenerTodas();
        public List<Plancha> ObtenerPorVotacion(int idVot) => _repo.ObtenerPorVotacion(idVot);

        public (bool ok, string mensaje) Guardar(Plancha p, bool esNueva)
        {
            if (string.IsNullOrWhiteSpace(p.Nombre)) return (false, "El nombre de la plancha es requerido.");
            try
            {
                bool r = esNueva ? _repo.Insertar(p) : _repo.Actualizar(p);
                return (r, esNueva ? "Plancha creada correctamente." : "Plancha actualizada.");
            }
            catch (Exception ex) { return (false, $"Error: {ex.Message}"); }
        }

        public (bool ok, string mensaje) Eliminar(int id)
        {
            try { return (_repo.Eliminar(id), "Plancha desactivada."); }
            catch (Exception ex) { return (false, $"Error: {ex.Message}"); }
        }
    }

    public class VotacionController
    {
        private readonly VotacionRepositorio _repo = new VotacionRepositorio();
        private readonly VotoRepositorio _votos = new VotoRepositorio();
        private readonly PlanchaRepositorio _planchas = new PlanchaRepositorio();

        public List<Votacion> ObtenerTodas() => _repo.ObtenerTodas();
        public List<Votacion> ObtenerActivas() => _repo.ObtenerActivas();
        public Votacion ObtenerPorId(int id) => _repo.ObtenerPorId(id);

        public (bool ok, string mensaje) Crear(Votacion v)
        {
            if (string.IsNullOrWhiteSpace(v.Nombre)) return (false, "El nombre es requerido.");
            if (v.FechaFin <= v.FechaInicio) return (false, "La fecha fin debe ser mayor a la de inicio.");
            try { return (_repo.Insertar(v), "Votación creada correctamente."); }
            catch (Exception ex) { return (false, $"Error: {ex.Message}"); }
        }

        public (bool ok, string mensaje) CambiarEstado(int id, string estado)
        {
            try { return (_repo.CambiarEstado(id, estado), $"Votación marcada como {estado}."); }
            catch (Exception ex) { return (false, $"Error: {ex.Message}"); }
        }

        public (bool ok, string mensaje) AsignarPlancha(int idVot, int idPlancha)
        {
            try { return (_repo.AsignarPlancha(idVot, idPlancha), "Plancha asignada."); }
            catch (Exception ex) { return (false, $"Error: {ex.Message}"); }
        }

        public (bool ok, string mensaje) EliminarPlancha(int idVot, int idPlancha)
        {
            try { return (_repo.EliminarPlancha(idVot, idPlancha), "Plancha removida."); }
            catch (Exception ex) { return (false, $"Error: {ex.Message}"); }
        }

        public (EstadisticaGeneral gen, List<EstadisticaPlancha> planchas)
            ObtenerEstadisticas(int idVotacion) => _votos.ObtenerEstadisticas(idVotacion);

        public DataTable ObtenerReporteGeneral() => _votos.ObtenerReporteGeneral();
    }

    public class VotoController
    {
        private readonly VotoRepositorio _repo = new VotoRepositorio();

        public (bool ok, string mensaje) Votar(int idUsuario, int idVotacion, int? idPlancha, bool esNulo)
        {
            try
            {
                if (_repo.YaVoto(idUsuario, idVotacion))
                    return (false, "⚠ Ya emitió su voto en esta votación.");

                _repo.RegistrarVoto(idUsuario, idVotacion, idPlancha, esNulo);
                return (true, "✔ Voto registrado exitosamente. Gracias por participar.");
            }
            catch (Exception ex) { return (false, $"Error: {ex.Message}"); }
        }

        public bool YaVoto(int idUsuario, int idVotacion) => _repo.YaVoto(idUsuario, idVotacion);
    }

    public class PadronController
    {
        private readonly PadronRepositorio _repo = new PadronRepositorio();

        public List<Padron> ObtenerTodos() => _repo.ObtenerTodos();

        public (bool ok, string mensaje) Guardar(Padron p, bool esNuevo)
        {
            if (string.IsNullOrWhiteSpace(p.Nombre)) return (false, "El nombre es requerido.");
            try
            {
                bool r = esNuevo ? _repo.Insertar(p) : _repo.Actualizar(p);
                return (r, esNuevo ? "Padrón creado." : "Padrón actualizado.");
            }
            catch (Exception ex) { return (false, $"Error: {ex.Message}"); }
        }

        public (bool ok, string mensaje) Eliminar(int id)
        {
            try { return (_repo.Eliminar(id), "Padrón eliminado."); }
            catch (Exception ex) { return (false, $"Error: {ex.Message}"); }
        }
    }

    public class CandidatoController
    {
        private readonly CandidatoRepositorio _repo = new CandidatoRepositorio();

        public List<Candidato> ObtenerPorPlancha(int id) => _repo.ObtenerPorPlancha(id);
        public List<Candidato> ObtenerTodos() => _repo.ObtenerTodos();

        public (bool ok, string mensaje) Guardar(Candidato c)
        {
            if (string.IsNullOrWhiteSpace(c.Nombre)) return (false, "El nombre es requerido.");
            if (string.IsNullOrWhiteSpace(c.Cargo)) return (false, "El cargo es requerido.");
            try { return (_repo.Insertar(c), "Candidato agregado."); }
            catch (Exception ex) { return (false, $"Error: {ex.Message}"); }
        }

        public (bool ok, string mensaje) Eliminar(int id)
        {
            try { return (_repo.Eliminar(id), "Candidato eliminado."); }
            catch (Exception ex) { return (false, $"Error: {ex.Message}"); }
        }
    }
}