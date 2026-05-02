// =============================================
// MODELS - Clases del Dominio
// Archivo: Models/Models.cs
// =============================================

using System;

namespace SistemaElectoral.Models
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string Matricula { get; set; }
        public string Curso { get; set; }
        public string Seccion { get; set; }
        public string Rol { get; set; }
        public string NombreUsuario { get; set; }
        public string Password { get; set; }
        public bool Activo { get; set; }

        public override string ToString() => $"{Nombre} ({Matricula})";
    }

    public class Padron
    {
        public int IdPadron { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        public override string ToString() => Nombre;
    }

    public class Plancha
    {
        public int IdPlancha { get; set; }
        public string Nombre { get; set; }
        public string Logo { get; set; }
        public string Descripcion { get; set; }
        public bool Activa { get; set; }

        public override string ToString() => Nombre;
    }

    public class Candidato
    {
        public int IdCandidato { get; set; }
        public string Nombre { get; set; }
        public string Cargo { get; set; }
        public int IdPlancha { get; set; }
        public string NombrePlancha { get; set; }
    }

    public class Votacion
    {
        public int IdVotacion { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public int IdPadron { get; set; }
        public string NombrePadron { get; set; }
        public string Estado { get; set; }

        public TimeSpan TiempoRestante =>
            FechaFin > DateTime.Now ? FechaFin - DateTime.Now : TimeSpan.Zero;

        public override string ToString() => Nombre;
    }

    public class Voto
    {
        public int IdVoto { get; set; }
        public int IdUsuario { get; set; }
        public int IdVotacion { get; set; }
        public int? IdPlancha { get; set; }
        public bool EsNulo { get; set; }
        public DateTime Fecha { get; set; }
    }

    // DTOs para estadísticas
    public class EstadisticaGeneral
    {
        public int TotalPadron { get; set; }
        public int TotalVotos { get; set; }
        public int VotosNulos { get; set; }
        public int VotosValidos { get; set; }
        public decimal PorcentajeParticipacion { get; set; }
        public decimal PorcentajeNulos { get; set; }
    }

    public class EstadisticaPlancha
    {
        public int IdPlancha { get; set; }
        public string NombrePlancha { get; set; }
        public int TotalVotos { get; set; }
        public decimal Porcentaje { get; set; }
    }

    public class SesionUsuario
    {
        private static SesionUsuario _instancia;
        public static SesionUsuario Instancia =>
            _instancia ?? (_instancia = new SesionUsuario());

        public Usuario UsuarioActual { get; set; }
        public bool EstaLogueado => UsuarioActual != null;

        public void Cerrar() { UsuarioActual = null; }
    }
}