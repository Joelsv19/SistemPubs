
using SistemPubs.Modelos;
using SistemPubs.Modelos.BaseDatos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SistemPubs.Controladores
{
    public class ControladorEditoriales
    {
        private AyudanteBaseDatos ayudanteBD;

        public ControladorEditoriales()
        {
            ayudanteBD = new AyudanteBaseDatos();
        }

        public List<Editorial> ObtenerTodas()
        {
            var editoriales = new List<Editorial>();

            try
            {
                using (SqlConnection conexion = ayudanteBD.ObtenerConexion())
                {
                    conexion.Open();
                    string consulta = "SELECT pub_id, pub_name, city, state, country FROM publishers";

                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            editoriales.Add(new Editorial
                            {
                                IdEditorial = lector["pub_id"].ToString(),
                                Nombre = lector["pub_name"].ToString(),
                                Ciudad = lector["city"].ToString(),
                                Estado = lector["state"].ToString(),
                                Pais = lector["country"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener editoriales: {ex.Message}");
            }

            return editoriales;
        }
    }
}