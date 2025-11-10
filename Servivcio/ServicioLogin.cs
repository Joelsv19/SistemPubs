
using SistemPubs.Modelos.BaseDatos;
using System.Data.SqlClient;

namespace SistemPubs.Servicios
{
    public class ServicioLogin
    {
        private AyudanteBaseDatos ayudanteBD;

        public ServicioLogin()
        {
            ayudanteBD = new AyudanteBaseDatos();
        }

        public bool ValidarUsuario(string usuario, string contraseña)
        {
            try
            {
                using (SqlConnection conexion = ayudanteBD.ObtenerConexion())
                {
                    conexion.Open();
                    string consulta = @"
                        SELECT COUNT(*) FROM usuarios 
                        WHERE nombre_usuario = @Usuario AND contraseña = @Contraseña";

                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@Usuario", usuario);
                        comando.Parameters.AddWithValue("@Contraseña", contraseña);

                        int count = (int)comando.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        public void CrearUsuarioDemo()
        {
            try
            {
                using (SqlConnection conexion = ayudanteBD.ObtenerConexion())
                {
                    conexion.Open();

                    // Verificar si la tabla existe
                    string verificarTablaQuery = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='usuarios' AND xtype='U')
                        CREATE TABLE usuarios (
                            id INT IDENTITY(1,1) PRIMARY KEY,
                            nombre_usuario VARCHAR(50) NOT NULL,
                            contraseña VARCHAR(50) NOT NULL,
                            nombre_completo VARCHAR(100),
                            fecha_creacion DATETIME DEFAULT GETDATE()
                        )";

                    using (SqlCommand comando = new SqlCommand(verificarTablaQuery, conexion))
                    {
                        comando.ExecuteNonQuery();
                    }

                    // Insertar usuario demo
                    string insertarQuery = @"
                        IF NOT EXISTS (SELECT * FROM usuarios WHERE nombre_usuario = 'admin')
                        INSERT INTO usuarios (nombre_usuario, contraseña, nombre_completo) 
                        VALUES ('admin', '1234', 'Administrador del Sistema')";

                    using (SqlCommand comando = new SqlCommand(insertarQuery, conexion))
                    {
                        comando.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // Manejar error silenciosamente
            }
        }
    }
}