using System;

namespace SistemPubs.Modelos
{
    public class Empleado
    {
        public string IdEmpleado { get; set; }
        public string Nombre { get; set; }
        public string Inicial { get; set; }
        public string Apellido { get; set; }
        public int IdTrabajo { get; set; }
        public int NivelTrabajo { get; set; }
        public string IdEditorial { get; set; }
        public DateTime FechaContratacion { get; set; }
    }
}