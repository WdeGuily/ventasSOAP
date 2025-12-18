using System.ServiceModel;
using VentasSOAP.Server.Modelos;

namespace VentasSOAP.Server.Interfaces
{
    /// <summary>
    /// Interfaz IFactura - Define los contratos del servicio de facturación SOAP
    /// </summary>
    [ServiceContract(Namespace = "http://ventas.com/facturacion")]
    public interface IFactura
    {
        /// <summary>
        /// Contrato para registrar una factura con su detalle
        /// </summary>
        [OperationContract]
        string RegistrarFactura(Factura factura, Detalle detalle);

        /// <summary>
        /// Contrato para obtener todas las facturas registradas
        /// </summary>
        [OperationContract]
        List<Factura> ObtenerFacturas();

        /// <summary>
        /// Contrato para obtener una factura por su ID
        /// </summary>
        [OperationContract]
        Factura? ObtenerFacturaPorId(int idFactura);

        /// <summary>
        /// Contrato para agregar un detalle a una factura existente
        /// </summary>
        [OperationContract]
        string AgregarDetalleAFactura(int idFactura, Detalle detalle);
    }
}
