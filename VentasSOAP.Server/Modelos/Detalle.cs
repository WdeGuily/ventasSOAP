using System.Runtime.Serialization;

namespace VentasSOAP.Server.Modelos
{
    /// <summary>
    /// Modelo Detalle - Representa el detalle de una factura
    /// </summary>
    [DataContract]
    public class Detalle
    {
        [DataMember]
        public int IdDetalle { get; set; }

        [DataMember]
        public int IdFactura { get; set; }

        [DataMember]
        public string Producto { get; set; } = string.Empty;

        [DataMember]
        public int Cantidad { get; set; }

        [DataMember]
        public double PrecioUnitario { get; set; }

        [DataMember]
        public double Subtotal { get; set; }

        // Constructor vacío
        public Detalle() { }

        // Constructor con parámetros
        public Detalle(int idDetalle, int idFactura, string producto, int cantidad, double precioUnitario)
        {
            IdDetalle = idDetalle;
            IdFactura = idFactura;
            Producto = producto;
            Cantidad = cantidad;
            PrecioUnitario = precioUnitario;
            Subtotal = cantidad * precioUnitario;
        }

        // Método para calcular el subtotal
        public void CalcularSubtotal()
        {
            Subtotal = Cantidad * PrecioUnitario;
        }
    }
}
