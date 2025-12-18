using SoapCore;
using VentasSOAP.Server.Interfaces;
using VentasSOAP.Server.Servicios;

var builder = WebApplication.CreateBuilder(args);

// Registrar el servicio de facturación
builder.Services.AddSingleton<IFactura, FacturaServicio>();

// Configurar SoapCore
builder.Services.AddSoapCore();

var app = builder.Build();

// Configurar el endpoint SOAP
app.UseSoapEndpoint<IFactura>("/facturacion.asmx", new SoapEncoderOptions());

// Página de inicio
app.MapGet("/", () => @"
    <html>
    <head><title>VentasSOAP - Servicio de Facturación</title></head>
    <body>
        <h1>Servicio de Facturación SOAP</h1>
        <p>El servicio SOAP está disponible en:</p>
        <ul>
            <li><a href='/facturacion.asmx'>Endpoint SOAP</a></li>
            <li><a href='/facturacion.asmx?wsdl'>WSDL</a></li>
        </ul>
        <h2>Operaciones disponibles:</h2>
        <ul>
            <li><strong>RegistrarFactura</strong> - Registra una nueva factura con detalle</li>
            <li><strong>ObtenerFacturas</strong> - Lista todas las facturas</li>
            <li><strong>ObtenerFacturaPorId</strong> - Busca factura por ID</li>
            <li><strong>AgregarDetalleAFactura</strong> - Agrega detalle a factura existente</li>
        </ul>
    </body>
    </html>
").Produces(200, contentType: "text/html");

Console.WriteLine("============================================");
Console.WriteLine("Servicio de Facturación SOAP publicado");
Console.WriteLine("URL del servicio: http://localhost:5000/facturacion.asmx");
Console.WriteLine("WSDL disponible en: http://localhost:5000/facturacion.asmx?wsdl");
Console.WriteLine("============================================");

app.Run("http://localhost:5000");
