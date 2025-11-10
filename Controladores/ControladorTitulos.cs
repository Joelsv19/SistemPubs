
using SistemPubs.Modelos;
using SistemPubs.Modelos.BaseDatos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SistemPubs.Controladores
{
    public class ControladorTitulos
    {
        private AyudanteBaseDatos ayudanteBD;

        public ControladorTitulos()
        {
            ayudanteBD = new AyudanteBaseDatos();
        }

        public List<Titulo> ObtenerTodos()
        {
            var titulos = new List<Titulo>();

            try
            {
                using (SqlConnection conexion = ayudanteBD.ObtenerConexion())
                {
                    conexion.Open();
                    string consulta = @"SELECT title_id, title, type, pub_id, price, advance, 
                                       royalty, ytd_sales, notes, pubdate 
                                       FROM titles";

                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            titulos.Add(new Titulo
                            {
                                IdTitulo = lector["title_id"].ToString(),
                                NombreTitulo = lector["title"].ToString(),
                                Tipo = lector["type"].ToString(),
                                IdEditorial = lector["pub_id"].ToString(),
                                Precio = lector["price"] as decimal?,
                                Adelanto = lector["advance"] as decimal?,
                                Regalias = lector["royalty"] as int?,
                                VentasAnio = lector["ytd_sales"] as int?,
                                Notas = lector["notes"].ToString(),
                                FechaPublicacion = (DateTime)lector["pubdate"]
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener títulos: {ex.Message}");
            }

            return titulos;
        }

        public List<string> ObtenerTipos()
        {
            var tipos = new List<string>();

            try
            {
                using (SqlConnection conexion = ayudanteBD.ObtenerConexion())
                {
                    conexion.Open();
                    string consulta = "SELECT DISTINCT type FROM titles WHERE type IS NOT NULL";

                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            tipos.Add(lector["type"].ToString());
                        }
                    }
                }
            }
            catch
            {
                // Si hay error, retornar lista vacía
            }

            return tipos;
        }
    }
}