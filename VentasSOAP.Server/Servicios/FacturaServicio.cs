using VentasSOAP.Server.Interfaces;
using VentasSOAP.Server.Modelos;

namespace VentasSOAP.Server.Servicios
{
    /// <summary>
    /// Servicio de Facturación - Implementación del servicio SOAP
    /// </summary>
    public class FacturaServicio : IFactura
    {
        // Lista estática para almacenar las facturas (simula una base de datos)
        private static List<Factura> _listaFacturas = new List<Factura>();
        private static int _contadorIdFactura = 1;
        private static int _contadorIdDetalle = 1;

        /// <summary>
        /// Registra una nueva factura con su detalle
        /// </summary>
        public string RegistrarFactura(Factura factura, Detalle detalle)
        {
            try
            {
                // Validar que los objetos no sean nulos
                if (factura == null)
                {
                    return "Error: La factura no puede ser nula";
                }
                if (detalle == null)
                {
                    return "Error: El detalle no puede ser nulo";
                }

                // Asignar fecha actual si no tiene
                if (string.IsNullOrEmpty(factura.Fecha))
                {
                    factura.Fecha = DateTime.Now.ToString("yyyy-MM-dd");
                }

                // Inicializar la lista de detalles si es nula
                if (factura.Detalles == null)
                {
                    factura.Detalles = new List<Detalle>();
                }

                // Asignar ID automático a la factura
                factura.IdFactura = _contadorIdFactura++;

                // Asignar ID automático al detalle
                detalle.IdDetalle = _contadorIdDetalle++;
                detalle.IdFactura = factura.IdFactura;
                detalle.CalcularSubtotal();

                // Agregar el detalle a la factura
                factura.Detalles.Add(detalle);
                factura.CalcularTotal();

                // Agregar la factura a la lista
                _listaFacturas.Add(factura);

                return $"Factura registrada exitosamente. ID: {factura.IdFactura}, Número: {factura.NumeroFactura}, Total: ${factura.Total}";
            }
            catch (Exception ex)
            {
                return $"Error al registrar la factura: {ex.Message}";
            }
        }

        /// <summary>
        /// Obtiene todas las facturas registradas
        /// </summary>
        public List<Factura> ObtenerFacturas()
        {
            return _listaFacturas;
        }

        /// <summary>
        /// Obtiene una factura por su ID
        /// </summary>
        public Factura? ObtenerFacturaPorId(int idFactura)
        {
            return _listaFacturas.FirstOrDefault(f => f.IdFactura == idFactura);
        }

        /// <summary>
        /// Agrega un detalle a una factura existente
        /// </summary>
        public string AgregarDetalleAFactura(int idFactura, Detalle detalle)
        {
            try
            {
                var factura = ObtenerFacturaPorId(idFactura);

                if (factura == null)
                {
                    return $"Error: No se encontró la factura con ID: {idFactura}";
                }

                // Asignar ID automático al detalle
                detalle.IdDetalle = _contadorIdDetalle++;
                detalle.IdFactura = idFactura;
                detalle.CalcularSubtotal();

                // Agregar el detalle a la factura
                factura.AgregarDetalle(detalle);

                return $"Detalle agregado exitosamente a la factura {factura.NumeroFactura}. Nuevo total: ${factura.Total}";
            }
            catch (Exception ex)
            {
                return $"Error al agregar el detalle: {ex.Message}";
            }
        }
    }
}
