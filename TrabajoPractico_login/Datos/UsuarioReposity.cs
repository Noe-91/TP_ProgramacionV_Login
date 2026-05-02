using System;
using System.Data;
using System.Data.SqlClient;

namespace TrabajoPractico_login.Datos
{
    public class UsuarioRepository
    {
        private readonly Conexion conexion = new Conexion();

        public bool ValidarLogin(string usuario, string contrasena)
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("sp_ValidarLogin", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Usuario", usuario);
                    cmd.Parameters.AddWithValue("@Contrasena", contrasena);

                    int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
                    return cantidad > 0;
                }
            }
        }

        public bool ExisteUsuario(string usuario)
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("sp_ExisteUsuario", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Usuario", usuario);

                    int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
                    return cantidad > 0;
                }
            }
        }

        public bool InsertarUsuario(string usuario, string contrasena)
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("sp_InsertarUsuario", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Usuario", usuario);
                    cmd.Parameters.AddWithValue("@Contrasena", contrasena);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}