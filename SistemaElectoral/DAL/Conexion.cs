// =============================================
// DAL - Data Access Layer
// Archivo: DAL/Conexion.cs
// =============================================

using System;
using System.Data;
using System.Data.SqlClient;

namespace SistemaElectoral.DAL
{
    public static class Conexion
    {
        // *** CAMBIA ESTO SEGUN TU SERVIDOR ***
        private static readonly string _cadena = @"Server=localhost;Database=SistemaElectoralEstudiantil;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection ObtenerConexion()
        {
            var conn = new SqlConnection(_cadena);
            conn.Open();
            return conn;
        }

        public static bool ProbarConexion()
        {
            try
            {
                using (var conn = ObtenerConexion()) return true;
            }
            catch (Exception ex)
            {
                // Esto lanzará una ventana con el error real cuando intentes loguear
                System.Windows.Forms.MessageBox.Show("ERROR REAL: " + ex.Message);
                return false;
            }
        }
    }
}