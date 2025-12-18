using CoreWCF;
using Stuart.Models;

namespace Stuart.Services
{
    [ServiceContract]
    public interface IFacturaService
    {
        [OperationContract]
        bool CrearFactura(Factura factura, List<Detalle> detalles);

        [OperationContract]
        Factura ObtenerFactura(int id);

        [OperationContract]
        List<Factura> ObtenerTodasLasFacturas();

        [OperationContract]
        bool ActualizarFactura(Factura factura);

        [OperationContract]
        bool AnularFactura(int id);

        [OperationContract]
        List<Factura> BuscarFacturasPorCliente(string nombreCliente);

        [OperationContract]
        List<Factura> BuscarFacturasPorFecha(DateTime fechaInicio, DateTime fechaFin);
    }
}
