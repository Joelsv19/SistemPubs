using System;

namespace SistemPubs.Modelos
{
    public class Venta
    {
        public string IdTienda { get; set; }
        public string NumeroOrden { get; set; }
        public DateTime FechaOrden { get; set; }
        public int Cantidad { get; set; }
        public string TerminosPago { get; set; }
        public string IdTitulo { get; set; }
    }
}