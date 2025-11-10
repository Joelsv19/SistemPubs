
using SistemPubs.Modelos;
using SistemPubs.Modelos.BaseDatos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SistemPubs.Controladores
{
    public class ControladorVentas
    {
        private AyudanteBaseDatos ayudanteBD;

        public ControladorVentas()
        {
            ayudanteBD = new AyudanteBaseDatos();
        }

        public List<Venta> ObtenerTodas()
        {
            var ventas = new List<Venta>();

            try
            {
                using (SqlConnection conexion = ayudanteBD.ObtenerConexion())
                {
                    conexion.Open();
                    string consulta = @"SELECT stor_id, ord_num, ord_date, qty, payterms, title_id 
                                       FROM sales";

                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            ventas.Add(new Venta
                            {
                                IdTienda = lector["stor_id"].ToString(),
                                NumeroOrden = lector["ord_num"].ToString(),
                                FechaOrden = (DateTime)lector["ord_date"],
                                Cantidad = (int)lector["qty"],
                                TerminosPago = lector["payterms"].ToString(),
                                IdTitulo = lector["title_id"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener ventas: {ex.Message}");
            }

            return ventas;
        }

        public decimal ObtenerTotalVentas()
        {
            try
            {
                using (SqlConnection conexion = ayudanteBD.ObtenerConexion())
                {
                    conexion.Open();
                    string consulta = "SELECT SUM(qty) as Total FROM sales";

                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    {
                        var result = comando.ExecuteScalar();
                        return result != DBNull.Value ? Convert.ToDecimal(result) : 0;
                    }
                }
            }
            catch
            {
                return 0;
            }
        }
    }
}