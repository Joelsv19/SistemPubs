using System;

namespace SistemPubs.Modelos
{
    public class Titulo
    {
        public string IdTitulo { get; set; }
        public string NombreTitulo { get; set; }
        public string Tipo { get; set; }
        public string IdEditorial { get; set; }
        public decimal? Precio { get; set; }
        public decimal? Adelanto { get; set; }
        public int? Regalias { get; set; }
        public int? VentasAnio { get; set; }
        public string Notas { get; set; }
        public DateTime FechaPublicacion { get; set; }
    }
}