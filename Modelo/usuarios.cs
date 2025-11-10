using System;

namespace SistemPubs.Modelos
{
    public class Usuario
    {
        public int Id { get; set; }
        public string NombreUsuario { get; set; }
        public string Contraseña { get; set; }
        public string NombreCompleto { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}