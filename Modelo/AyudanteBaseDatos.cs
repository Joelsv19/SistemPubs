using System.Data.SqlClient;
using System.Configuration;

namespace SistemPubs.Modelos.BaseDatos
{
    public class AyudanteBaseDatos
    {
        private string cadenaConexion;

        public AyudanteBaseDatos()
        {
            cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionPubs"].ConnectionString;
        }

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }

        public bool ProbarConexion()
        {
            try
            {
                using (var conexion = ObtenerConexion())
                {
                    conexion.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}