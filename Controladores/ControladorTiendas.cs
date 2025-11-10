
using SistemPubs.Modelos;
using SistemPubs.Modelos.BaseDatos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SistemPubs.Controladores
{
    public class ControladorTiendas
    {
        private AyudanteBaseDatos ayudanteBD;

        public ControladorTiendas()
        {
            ayudanteBD = new AyudanteBaseDatos();
        }

        public List<Tienda> ObtenerTodas()
        {
            var tiendas = new List<Tienda>();

            try
            {
                using (SqlConnection conexion = ayudanteBD.ObtenerConexion())
                {
                    conexion.Open();
                    string consulta = "SELECT stor_id, stor_name, stor_address, city, state, zip FROM stores";

                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            tiendas.Add(new Tienda
                            {
                                IdTienda = lector["stor_id"].ToString(),
                                Nombre = lector["stor_name"].ToString(),
                                Direccion = lector["stor_address"].ToString(),
                                Ciudad = lector["city"].ToString(),
                                Estado = lector["state"].ToString(),
                                CodigoPostal = lector["zip"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener tiendas: {ex.Message}");
            }

            return tiendas;
        }
    }
}