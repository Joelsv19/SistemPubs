
using SistemPubs.Modelos;
using SistemPubs.Modelos.BaseDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SistemPubs.Controladores
{
    public class ControladorAutores
    {
        private AyudanteBaseDatos ayudanteBD;

        public ControladorAutores()
        {
            ayudanteBD = new AyudanteBaseDatos();
        }

        public List<Autor> ObtenerTodos()
        {
            var autores = new List<Autor>();

            try
            {
                using (SqlConnection conexion = ayudanteBD.ObtenerConexion())
                {
                    conexion.Open();
                    string consulta = "SELECT au_id, au_lname, au_fname, phone, address, city, state, zip, contract FROM authors";

                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            autores.Add(new Autor
                            {
                                IdAutor = lector["au_id"].ToString(),
                                Apellido = lector["au_lname"].ToString(),
                                Nombre = lector["au_fname"].ToString(),
                                Telefono = lector["phone"].ToString(),
                                Direccion = lector["address"].ToString(),
                                Ciudad = lector["city"].ToString(),
                                Estado = lector["state"].ToString(),
                                CodigoPostal = lector["zip"].ToString(),
                                Contrato = (bool)lector["contract"]
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener autores: {ex.Message}");
            }

            return autores;
        }

        public bool Insertar(Autor autor)
        {
            try
            {
                using (SqlConnection conexion = ayudanteBD.ObtenerConexion())
                {
                    conexion.Open();
                    string consulta = @"INSERT INTO authors 
                                      (au_id, au_lname, au_fname, phone, address, city, state, zip, contract) 
                                      VALUES (@IdAutor, @Apellido, @Nombre, @Telefono, @Direccion, @Ciudad, @Estado, @CodigoPostal, @Contrato)";

                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@IdAutor", autor.IdAutor);
                        comando.Parameters.AddWithValue("@Apellido", autor.Apellido);
                        comando.Parameters.AddWithValue("@Nombre", autor.Nombre);
                        comando.Parameters.AddWithValue("@Telefono", autor.Telefono);
                        comando.Parameters.AddWithValue("@Direccion", (object)autor.Direccion ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@Ciudad", (object)autor.Ciudad ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@Estado", (object)autor.Estado ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@CodigoPostal", (object)autor.CodigoPostal ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@Contrato", autor.Contrato);

                        return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        public bool Actualizar(Autor autor)
        {
            try
            {
                using (SqlConnection conexion = ayudanteBD.ObtenerConexion())
                {
                    conexion.Open();
                    string consulta = @"UPDATE authors SET 
                                      au_lname = @Apellido, au_fname = @Nombre, phone = @Telefono,
                                      address = @Direccion, city = @Ciudad, state = @Estado, 
                                      zip = @CodigoPostal, contract = @Contrato
                                      WHERE au_id = @IdAutor";

                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@IdAutor", autor.IdAutor);
                        comando.Parameters.AddWithValue("@Apellido", autor.Apellido);
                        comando.Parameters.AddWithValue("@Nombre", autor.Nombre);
                        comando.Parameters.AddWithValue("@Telefono", autor.Telefono);
                        comando.Parameters.AddWithValue("@Direccion", (object)autor.Direccion ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@Ciudad", (object)autor.Ciudad ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@Estado", (object)autor.Estado ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@CodigoPostal", (object)autor.CodigoPostal ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@Contrato", autor.Contrato);

                        return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        public bool Eliminar(string idAutor)
        {
            try
            {
                using (SqlConnection conexion = ayudanteBD.ObtenerConexion())
                {
                    conexion.Open();
                    string consulta = "DELETE FROM authors WHERE au_id = @IdAutor";

                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@IdAutor", idAutor);
                        return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }
    }
}