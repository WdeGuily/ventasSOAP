# VentasSOAP - Servicio SOAP de Facturación

Proyecto de laboratorio para la materia **ISWD713 - Aplicaciones Móviles** que implementa un servicio SOAP de facturación utilizando .NET y SoapCore.

## 📋 Descripción

Este proyecto implementa un servicio web SOAP que permite gestionar facturas y sus detalles. Incluye operaciones para:

- Registrar nuevas facturas
- Consultar todas las facturas
- Buscar factura por ID
- Agregar detalles a facturas existentes

## 🏗️ Estructura del Proyecto

```
VentasSOAP/
├── VentasSOAP.Server/
│   ├── Modelos/
│   │   ├── Factura.cs      # Modelo de factura
│   │   └── Detalle.cs      # Modelo de detalle de factura
│   ├── Interfaces/
│   │   └── IFactura.cs     # Contrato del servicio SOAP
│   ├── Servicios/
│   │   └── FacturaServicio.cs  # Implementación del servicio
│   └── Program.cs          # Configuración de la aplicación
└── README.md
```

## 🚀 Tecnologías Utilizadas

| Tecnología | Versión |
|------------|---------|
| .NET | 10.0 |
| SoapCore | 1.2.1.12 |
| C# | 12.0 |

## 📦 Modelos

### Factura
| Campo | Tipo | Descripción |
|-------|------|-------------|
| IdFactura | int | Identificador único |
| NumeroFactura | string | Número de factura |
| Fecha | string | Fecha de emisión |
| Cliente | string | Nombre del cliente |
| Detalles | List<Detalle> | Lista de productos |
| Total | double | Total de la factura |

### Detalle
| Campo | Tipo | Descripción |
|-------|------|-------------|
| IdDetalle | int | Identificador único |
| IdFactura | int | ID de factura asociada |
| Producto | string | Nombre del producto |
| Cantidad | int | Cantidad |
| PrecioUnitario | double | Precio por unidad |
| Subtotal | double | Cantidad × Precio |

## 🔧 Operaciones del Servicio SOAP

| Operación | Descripción | Parámetros |
|-----------|-------------|------------|
| `RegistrarFactura` | Crea una nueva factura | Factura, Detalle |
| `ObtenerFacturas` | Lista todas las facturas | - |
| `ObtenerFacturaPorId` | Busca factura por ID | idFactura |
| `AgregarDetalleAFactura` | Agrega producto a factura | idFactura, Detalle |

## ▶️ Ejecución

### Requisitos
- .NET SDK 10.0 o superior

### Comandos

```bash
# Navegar al proyecto
cd VentasSOAP.Server

# Compilar
dotnet build

# Ejecutar
dotnet run
```

### URLs del Servicio
- **Servicio SOAP**: http://localhost:5000/facturacion.asmx
- **WSDL**: http://localhost:5000/facturacion.asmx?wsdl

## 🧪 Pruebas con SoapUI

1. Abrir SoapUI
2. Crear nuevo proyecto SOAP
3. Ingresar WSDL: `http://localhost:5000/facturacion.asmx?wsdl`
4. Ejecutar las operaciones

### Ejemplo de Request - RegistrarFactura

```xml
<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" 
                  xmlns:fac="http://ventas.com/facturacion" 
                  xmlns:ven="http://schemas.datacontract.org/2004/07/VentasSOAP.Server.Modelos">
   <soapenv:Header/>
   <soapenv:Body>
      <fac:RegistrarFactura>
         <fac:factura>
            <ven:Cliente>Juan Pérez</ven:Cliente>
            <ven:NumeroFactura>FAC-001</ven:NumeroFactura>
         </fac:factura>
         <fac:detalle>
            <ven:Cantidad>2</ven:Cantidad>
            <ven:PrecioUnitario>1500</ven:PrecioUnitario>
            <ven:Producto>Laptop HP</ven:Producto>
         </fac:detalle>
      </fac:RegistrarFactura>
   </soapenv:Body>
</soapenv:Envelope>
```

## 👤 Autor

**William Enriquez**

## 📄 Licencia

Este proyecto es parte de un laboratorio académico.
