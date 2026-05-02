// =============================================
// DAL - Repositorios
// Archivo: DAL/Repositorios.cs
// =============================================

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SistemaElectoral.Models;

namespace SistemaElectoral.DAL
{
    // ---------- USUARIO ----------
    public class UsuarioRepositorio
    {
        public Usuario Login(string usuario, string password)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand("sp_Login", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Usuario", usuario);
                cmd.Parameters.AddWithValue("@Password", password);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return MapearUsuario(reader);
                }
            }
            return null;
        }

        public List<Usuario> ObtenerTodos()
        {
            var lista = new List<Usuario>();
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "SELECT IdUsuario,Nombre,Matricula,Curso,Seccion,Rol,Usuario,Activo FROM Usuarios ORDER BY Nombre", conn))
            using (var reader = cmd.ExecuteReader())
                while (reader.Read()) lista.Add(MapearUsuario(reader));
            return lista;
        }

        public bool Insertar(Usuario u)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                @"INSERT INTO Usuarios(Nombre,Matricula,Curso,Seccion,Rol,Usuario,Password)
                  VALUES(@Nombre,@Matricula,@Curso,@Seccion,@Rol,@Usuario,@Password)", conn))
            {
                cmd.Parameters.AddWithValue("@Nombre", u.Nombre);
                cmd.Parameters.AddWithValue("@Matricula", u.Matricula);
                cmd.Parameters.AddWithValue("@Curso", u.Curso ?? "");
                cmd.Parameters.AddWithValue("@Seccion", u.Seccion ?? "");
                cmd.Parameters.AddWithValue("@Rol", u.Rol);
                cmd.Parameters.AddWithValue("@Usuario", u.NombreUsuario);
                cmd.Parameters.AddWithValue("@Password", u.Password);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Actualizar(Usuario u)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                @"UPDATE Usuarios SET Nombre=@Nombre,Matricula=@Matricula,Curso=@Curso,
                  Seccion=@Seccion,Rol=@Rol,Usuario=@Usuario,Activo=@Activo
                  WHERE IdUsuario=@Id", conn))
            {
                cmd.Parameters.AddWithValue("@Nombre", u.Nombre);
                cmd.Parameters.AddWithValue("@Matricula", u.Matricula);
                cmd.Parameters.AddWithValue("@Curso", u.Curso ?? "");
                cmd.Parameters.AddWithValue("@Seccion", u.Seccion ?? "");
                cmd.Parameters.AddWithValue("@Rol", u.Rol);
                cmd.Parameters.AddWithValue("@Usuario", u.NombreUsuario);
                cmd.Parameters.AddWithValue("@Activo", u.Activo);
                cmd.Parameters.AddWithValue("@Id", u.IdUsuario);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Eliminar(int id)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand("UPDATE Usuarios SET Activo=0 WHERE IdUsuario=@Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool CambiarPassword(int id, string nuevaPassword)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand("UPDATE Usuarios SET Password=@Pwd WHERE IdUsuario=@Id", conn))
            {
                cmd.Parameters.AddWithValue("@Pwd", nuevaPassword);
                cmd.Parameters.AddWithValue("@Id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private Usuario MapearUsuario(IDataReader r) => new Usuario
        {
            IdUsuario = Convert.ToInt32(r["IdUsuario"]),
            Nombre = r["Nombre"].ToString(),
            Matricula = r["Matricula"].ToString(),
            Curso = r["Curso"]?.ToString(),
            Seccion = r["Seccion"]?.ToString(),
            Rol = r["Rol"].ToString(),
            NombreUsuario = r["Usuario"].ToString(),
            Activo = r.GetOrdinal("Activo") >= 0 && r["Activo"] != DBNull.Value
                              && Convert.ToBoolean(r["Activo"])
        };
    }

    // ---------- PADRON ----------
    public class PadronRepositorio
    {
        public List<Padron> ObtenerTodos()
        {
            var lista = new List<Padron>();
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand("SELECT * FROM Padron ORDER BY Nombre", conn))
            using (var r = cmd.ExecuteReader())
                while (r.Read())
                    lista.Add(new Padron
                    {
                        IdPadron = Convert.ToInt32(r["IdPadron"]),
                        Nombre = r["Nombre"].ToString(),
                        Descripcion = r["Descripcion"]?.ToString()
                    });
            return lista;
        }

        public bool Insertar(Padron p)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "INSERT INTO Padron(Nombre,Descripcion) VALUES(@Nombre,@Desc)", conn))
            {
                cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@Desc", p.Descripcion ?? "");
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Actualizar(Padron p)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "UPDATE Padron SET Nombre=@Nombre,Descripcion=@Desc WHERE IdPadron=@Id", conn))
            {
                cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@Desc", p.Descripcion ?? "");
                cmd.Parameters.AddWithValue("@Id", p.IdPadron);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Eliminar(int id)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand("DELETE FROM Padron WHERE IdPadron=@Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }

    // ---------- PLANCHA ----------
    public class PlanchaRepositorio
    {
        public List<Plancha> ObtenerTodas()
        {
            var lista = new List<Plancha>();
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand("SELECT * FROM Planchas ORDER BY Nombre", conn))
            using (var r = cmd.ExecuteReader())
                while (r.Read())
                    lista.Add(new Plancha
                    {
                        IdPlancha = Convert.ToInt32(r["IdPlancha"]),
                        Nombre = r["Nombre"].ToString(),
                        Logo = r["Logo"]?.ToString(),
                        Descripcion = r["Descripcion"]?.ToString(),
                        Activa = Convert.ToBoolean(r["Activa"])
                    });
            return lista;
        }

        public List<Plancha> ObtenerPorVotacion(int idVotacion)
        {
            var lista = new List<Plancha>();
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                @"SELECT p.* FROM Planchas p
                  INNER JOIN VotacionPlanchas vp ON vp.IdPlancha = p.IdPlancha
                  WHERE vp.IdVotacion = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", idVotacion);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        lista.Add(new Plancha
                        {
                            IdPlancha = Convert.ToInt32(r["IdPlancha"]),
                            Nombre = r["Nombre"].ToString(),
                            Logo = r["Logo"]?.ToString(),
                            Descripcion = r["Descripcion"]?.ToString()
                        });
            }
            return lista;
        }

        public bool Insertar(Plancha p)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "INSERT INTO Planchas(Nombre,Logo,Descripcion) VALUES(@Nombre,@Logo,@Desc)", conn))
            {
                cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@Logo", (object)p.Logo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Desc", p.Descripcion ?? "");
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Actualizar(Plancha p)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "UPDATE Planchas SET Nombre=@Nombre,Logo=@Logo,Descripcion=@Desc,Activa=@Activa WHERE IdPlancha=@Id", conn))
            {
                cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@Logo", (object)p.Logo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Desc", p.Descripcion ?? "");
                cmd.Parameters.AddWithValue("@Activa", p.Activa);
                cmd.Parameters.AddWithValue("@Id", p.IdPlancha);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Eliminar(int id)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand("UPDATE Planchas SET Activa=0 WHERE IdPlancha=@Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }

    // ---------- CANDIDATO ----------
    public class CandidatoRepositorio
    {
        public List<Candidato> ObtenerPorPlancha(int idPlancha)
        {
            var lista = new List<Candidato>();
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                @"SELECT c.*, p.Nombre AS NombrePlancha FROM Candidatos c
                  INNER JOIN Planchas p ON p.IdPlancha = c.IdPlancha
                  WHERE c.IdPlancha = @Id ORDER BY c.Cargo", conn))
            {
                cmd.Parameters.AddWithValue("@Id", idPlancha);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        lista.Add(MapearCandidato(r));
            }
            return lista;
        }

        public List<Candidato> ObtenerTodos()
        {
            var lista = new List<Candidato>();
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                @"SELECT c.*, p.Nombre AS NombrePlancha FROM Candidatos c
                  INNER JOIN Planchas p ON p.IdPlancha = c.IdPlancha ORDER BY p.Nombre, c.Cargo", conn))
            using (var r = cmd.ExecuteReader())
                while (r.Read()) lista.Add(MapearCandidato(r));
            return lista;
        }

        public bool Insertar(Candidato c)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "INSERT INTO Candidatos(Nombre,Cargo,IdPlancha) VALUES(@Nombre,@Cargo,@IdPlancha)", conn))
            {
                cmd.Parameters.AddWithValue("@Nombre", c.Nombre);
                cmd.Parameters.AddWithValue("@Cargo", c.Cargo);
                cmd.Parameters.AddWithValue("@IdPlancha", c.IdPlancha);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Eliminar(int id)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand("DELETE FROM Candidatos WHERE IdCandidato=@Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private Candidato MapearCandidato(IDataReader r) => new Candidato
        {
            IdCandidato = Convert.ToInt32(r["IdCandidato"]),
            Nombre = r["Nombre"].ToString(),
            Cargo = r["Cargo"].ToString(),
            IdPlancha = Convert.ToInt32(r["IdPlancha"]),
            NombrePlancha = r["NombrePlancha"].ToString()
        };
    }

    // ---------- VOTACION ----------
    public class VotacionRepositorio
    {
        public List<Votacion> ObtenerTodas()
        {
            var lista = new List<Votacion>();
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                @"SELECT v.*, p.Nombre AS NombrePadron FROM Votaciones v
                  INNER JOIN Padron p ON p.IdPadron = v.IdPadron
                  ORDER BY v.FechaInicio DESC", conn))
            using (var r = cmd.ExecuteReader())
                while (r.Read()) lista.Add(MapearVotacion(r));
            return lista;
        }

        public Votacion ObtenerPorId(int id)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                @"SELECT v.*, p.Nombre AS NombrePadron FROM Votaciones v
                  INNER JOIN Padron p ON p.IdPadron = v.IdPadron
                  WHERE v.IdVotacion = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                using (var r = cmd.ExecuteReader())
                    if (r.Read()) return MapearVotacion(r);
            }
            return null;
        }

        public List<Votacion> ObtenerActivas()
        {
            var lista = new List<Votacion>();
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                @"SELECT v.*, p.Nombre AS NombrePadron FROM Votaciones v
                  INNER JOIN Padron p ON p.IdPadron = v.IdPadron
                  WHERE v.Estado = 'Activa' ORDER BY v.FechaFin", conn))
            using (var r = cmd.ExecuteReader())
                while (r.Read()) lista.Add(MapearVotacion(r));
            return lista;
        }

        public bool Insertar(Votacion v)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                @"INSERT INTO Votaciones(Nombre,FechaInicio,FechaFin,IdPadron,Estado)
                  VALUES(@Nombre,@Inicio,@Fin,@IdPadron,@Estado)", conn))
            {
                cmd.Parameters.AddWithValue("@Nombre", v.Nombre);
                cmd.Parameters.AddWithValue("@Inicio", v.FechaInicio);
                cmd.Parameters.AddWithValue("@Fin", v.FechaFin);
                cmd.Parameters.AddWithValue("@IdPadron", v.IdPadron);
                cmd.Parameters.AddWithValue("@Estado", v.Estado ?? "Pendiente");
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool CambiarEstado(int id, string estado)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand("UPDATE Votaciones SET Estado=@Estado WHERE IdVotacion=@Id", conn))
            {
                cmd.Parameters.AddWithValue("@Estado", estado);
                cmd.Parameters.AddWithValue("@Id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool AsignarPlancha(int idVotacion, int idPlancha)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "INSERT INTO VotacionPlanchas(IdVotacion,IdPlancha) VALUES(@V,@P)", conn))
            {
                cmd.Parameters.AddWithValue("@V", idVotacion);
                cmd.Parameters.AddWithValue("@P", idPlancha);
                try { return cmd.ExecuteNonQuery() > 0; }
                catch { return false; }
            }
        }

        public bool EliminarPlancha(int idVotacion, int idPlancha)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "DELETE FROM VotacionPlanchas WHERE IdVotacion=@V AND IdPlancha=@P", conn))
            {
                cmd.Parameters.AddWithValue("@V", idVotacion);
                cmd.Parameters.AddWithValue("@P", idPlancha);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private Votacion MapearVotacion(IDataReader r) => new Votacion
        {
            IdVotacion = Convert.ToInt32(r["IdVotacion"]),
            Nombre = r["Nombre"].ToString(),
            FechaInicio = Convert.ToDateTime(r["FechaInicio"]),
            FechaFin = Convert.ToDateTime(r["FechaFin"]),
            IdPadron = Convert.ToInt32(r["IdPadron"]),
            NombrePadron = r["NombrePadron"].ToString(),
            Estado = r["Estado"].ToString()
        };
    }

    // ---------- VOTOS ----------
    public class VotoRepositorio
    {
        public bool RegistrarVoto(int idUsuario, int idVotacion, int? idPlancha, bool esNulo)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand("sp_RegistrarVoto", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                cmd.Parameters.AddWithValue("@IdVotacion", idVotacion);
                cmd.Parameters.AddWithValue("@IdPlancha", (object)idPlancha ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EsNulo", esNulo);
                cmd.ExecuteNonQuery();
                return true;
            }
        }

        public bool YaVoto(int idUsuario, int idVotacion)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Votos WHERE IdUsuario=@U AND IdVotacion=@V", conn))
            {
                cmd.Parameters.AddWithValue("@U", idUsuario);
                cmd.Parameters.AddWithValue("@V", idVotacion);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public (EstadisticaGeneral general, List<EstadisticaPlancha> porPlancha)
            ObtenerEstadisticas(int idVotacion)
        {
            var general = new EstadisticaGeneral();
            var porPlancha = new List<EstadisticaPlancha>();

            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand("sp_EstadisticasVotacion", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdVotacion", idVotacion);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        general.TotalPadron = Convert.ToInt32(reader["TotalPadron"]);
                        general.TotalVotos = Convert.ToInt32(reader["TotalVotos"]);
                        general.VotosNulos = Convert.ToInt32(reader["VotosNulos"]);
                        general.VotosValidos = Convert.ToInt32(reader["VotosValidos"]);
                        general.PorcentajeParticipacion = Convert.ToDecimal(reader["PorcentajeParticipacion"]);
                        general.PorcentajeNulos = Convert.ToDecimal(reader["PorcentajeNulos"]);
                    }
                    if (reader.NextResult())
                        while (reader.Read())
                            porPlancha.Add(new EstadisticaPlancha
                            {
                                IdPlancha = Convert.ToInt32(reader["IdPlancha"]),
                                NombrePlancha = reader["NombrePlancha"].ToString(),
                                TotalVotos = Convert.ToInt32(reader["TotalVotos"]),
                                Porcentaje = Convert.ToDecimal(reader["Porcentaje"])
                            });
                }
            }
            return (general, porPlancha);
        }

        public DataTable ObtenerReporteGeneral()
        {
            var dt = new DataTable();
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new SqlCommand(
                @"SELECT v.IdVotacion, v.Nombre AS Votacion,
                         COUNT(vo.IdVoto) AS TotalVotos,
                         SUM(CASE WHEN vo.EsNulo=1 THEN 1 ELSE 0 END) AS Nulos,
                         SUM(CASE WHEN vo.EsNulo=0 THEN 1 ELSE 0 END) AS Validos,
                         v.Estado
                  FROM Votaciones v
                  LEFT JOIN Votos vo ON vo.IdVotacion = v.IdVotacion
                  GROUP BY v.IdVotacion, v.Nombre, v.Estado
                  ORDER BY v.IdVotacion", conn))
            using (var adapter = new SqlDataAdapter(cmd))
                adapter.Fill(dt);
            return dt;
        }
    }
}