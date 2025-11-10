
using SistemPubs.Modelos;
using SistemPubs.Modelos.BaseDatos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SistemPubs.Controladores
{
    public class ControladorEmpleados
    {
        private AyudanteBaseDatos ayudanteBD;

        public ControladorEmpleados()
        {
            ayudanteBD = new AyudanteBaseDatos();
        }

        public List<Empleado> ObtenerTodos()
        {
            var empleados = new List<Empleado>();

            try
            {
                using (SqlConnection conexion = ayudanteBD.ObtenerConexion())
                {
                    conexion.Open();
                    string consulta = @"SELECT emp_id, fname, minit, lname, job_id, job_lvl, 
                                       pub_id, hire_date FROM employee";

                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            empleados.Add(new Empleado
                            {
                                IdEmpleado = lector["emp_id"].ToString(),
                                Nombre = lector["fname"].ToString(),
                                Inicial = lector["minit"].ToString(),
                                Apellido = lector["lname"].ToString(),
                                IdTrabajo = (int)lector["job_id"],
                                NivelTrabajo = (int)lector["job_lvl"],
                                IdEditorial = lector["pub_id"].ToString(),
                                FechaContratacion = (DateTime)lector["hire_date"]
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener empleados: {ex.Message}");
            }

            return empleados;
        }
    }
}