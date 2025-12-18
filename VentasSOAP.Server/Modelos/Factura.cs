using System.Runtime.Serialization;

namespace VentasSOAP.Server.Modelos
{
    /// <summary>
    /// Modelo Factura - Representa una factura de venta
    /// </summary>
    [DataContract]
    public class Factura
    {
        [DataMember]
        public int IdFactura { get; set; }

        [DataMember]
        public string NumeroFactura { get; set; } = string.Empty;

        [DataMember]
        public string Fecha { get; set; } = string.Empty;

        [DataMember]
        public string Cliente { get; set; } = string.Empty;

        [DataMember]
        public List<Detalle> Detalles { get; set; } = new List<Detalle>();

        [DataMember]
        public double Total { get; set; }

        // Constructor vacío
        public Factura() { }

        // Constructor con parámetros
        public Factura(int idFactura, string numeroFactura, string fecha, string cliente)
        {
            IdFactura = idFactura;
            NumeroFactura = numeroFactura;
            Fecha = fecha;
            Cliente = cliente;
            Detalles = new List<Detalle>();
            Total = 0.0;
        }

        // Método para agregar un detalle
        public void AgregarDetalle(Detalle detalle)
        {
            Detalles.Add(detalle);
            CalcularTotal();
        }

        // Método para calcular el total de la factura
        public void CalcularTotal()
        {
            Total = 0.0;
            foreach (var detalle in Detalles)
            {
                Total += detalle.Subtotal;
            }
        }
    }
}
