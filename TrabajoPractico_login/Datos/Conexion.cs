using System.Configuration;
using System.Data.SqlClient;

namespace TrabajoPractico_login.Datos
{
    public class Conexion
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(connectionString);
        }
    }
}
