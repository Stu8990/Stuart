using Stuart.Models;

namespace Stuart.Services
{
    public class FacturaService : IFacturaService
    {
        // Lista en memoria para simular base de datos
        private static List<Factura> listaFacturas = new List<Factura>();
        private static int contadorId = 1;
        private static int contadorDetalleId = 1;

        // Constructor estático para inicializar datos de prueba
        static FacturaService()
        {
            // Factura 1
            var factura1 = new Factura
            {
                Id = contadorId++,
                NumeroFactura = "F001-00000001",
                ClienteInfo = new Cliente
                {
                    Nombre = "Juan Pérez",
                    NIT = "0614-150689-101-2",
                    DUI = "03456789-0",
                    DireccionCliente = new Direccion
                    {
                        Calle = "Calle Principal #123",
                        Ciudad = "San Salvador",
                        Departamento = "San Salvador",
                        CodigoPostal = "1101"
                    }
                },
                FechaEmision = DateTime.Now.AddDays(-5),
                Estado = "Pagada"
            };

            factura1.Detalles.Add(new Detalle
            {
                Id = contadorDetalleId++,
                FacturaId = factura1.Id,
                ProductoInfo = new Producto
                {
                    Codigo = "PROD001",
                    Nombre = "Laptop Dell",
                    Descripcion = "Laptop Dell Inspiron 15",
                    Categoria = "Electrónica"
                },
                Cantidad = 2,
                PrecioUnitario = 850.00m
            });

            factura1.Detalles.Add(new Detalle
            {
                Id = contadorDetalleId++,
                FacturaId = factura1.Id,
                ProductoInfo = new Producto
                {
                    Codigo = "PROD002",
                    Nombre = "Mouse Logitech",
                    Descripcion = "Mouse inalámbrico",
                    Categoria = "Accesorios"
                },
                Cantidad = 3,
                PrecioUnitario = 25.00m
            });

            foreach (var detalle in factura1.Detalles)
            {
                detalle.CalcularSubtotal();
            }
            factura1.CalcularTotal();
            listaFacturas.Add(factura1);

            // Factura 2
            var factura2 = new Factura
            {
                Id = contadorId++,
                NumeroFactura = "F001-00000002",
                ClienteInfo = new Cliente
                {
                    Nombre = "María García",
                    NIT = "0614-250790-102-3",
                    DUI = "04567890-1",
                    DireccionCliente = new Direccion
                    {
                        Calle = "Avenida Los Heroes #456",
                        Ciudad = "Santa Ana",
                        Departamento = "Santa Ana",
                        CodigoPostal = "2201"
                    }
                },
                FechaEmision = DateTime.Now.AddDays(-3),
                Estado = "Pendiente"
            };

            factura2.Detalles.Add(new Detalle
            {
                Id = contadorDetalleId++,
                FacturaId = factura2.Id,
                ProductoInfo = new Producto
                {
                    Codigo = "PROD003",
                    Nombre = "Monitor Samsung 24\"",
                    Descripcion = "Monitor Full HD",
                    Categoria = "Electrónica"
                },
                Cantidad = 1,
                PrecioUnitario = 180.00m
            });

            foreach (var detalle in factura2.Detalles)
            {
                detalle.CalcularSubtotal();
            }
            factura2.CalcularTotal();
            listaFacturas.Add(factura2);

            // Factura 3
            var factura3 = new Factura
            {
                Id = contadorId++,
                NumeroFactura = "F001-00000003",
                ClienteInfo = new Cliente
                {
                    Nombre = "Carlos López",
                    NIT = "0614-301085-103-4",
                    DUI = "05678901-2",
                    DireccionCliente = new Direccion
                    {
                        Calle = "Boulevard del Ejército #789",
                        Ciudad = "San Miguel",
                        Departamento = "San Miguel",
                        CodigoPostal = "3301"
                    }
                },
                FechaEmision = DateTime.Now.AddDays(-1),
                Estado = "Pagada"
            };

            factura3.Detalles.Add(new Detalle
            {
                Id = contadorDetalleId++,
                FacturaId = factura3.Id,
                ProductoInfo = new Producto
                {
                    Codigo = "PROD004",
                    Nombre = "Teclado Mecánico",
                    Descripcion = "Teclado RGB",
                    Categoria = "Accesorios"
                },
                Cantidad = 2,
                PrecioUnitario = 75.00m
            });

            factura3.Detalles.Add(new Detalle
            {
                Id = contadorDetalleId++,
                FacturaId = factura3.Id,
                ProductoInfo = new Producto
                {
                    Codigo = "PROD005",
                    Nombre = "Webcam HD",
                    Descripcion = "Cámara web 1080p",
                    Categoria = "Accesorios"
                },
                Cantidad = 1,
                PrecioUnitario = 45.00m
            });

            foreach (var detalle in factura3.Detalles)
            {
                detalle.CalcularSubtotal();
            }
            factura3.CalcularTotal();
            listaFacturas.Add(factura3);
        }

        // CREATE - Crear una nueva factura con sus detalles
        public bool CrearFactura(Factura factura, List<Detalle> detalles)
        {
            if (factura == null || detalles == null || detalles.Count == 0)
                return false;

            factura.Id = contadorId++;
            factura.NumeroFactura = $"F001-{factura.Id:D8}";
            factura.FechaEmision = DateTime.Now;
            factura.Estado = "Pendiente";

            // Asignar detalles a la factura
            foreach (var detalle in detalles)
            {
                detalle.Id = contadorDetalleId++;
                detalle.FacturaId = factura.Id;
                detalle.CalcularSubtotal();
                factura.Detalles.Add(detalle);
            }

            factura.CalcularTotal();
            listaFacturas.Add(factura);
            return true;
        }

        // READ - Obtener factura por ID
        public Factura ObtenerFactura(int id)
        {
            return listaFacturas.FirstOrDefault(f => f.Id == id);
        }

        // READ - Obtener todas las facturas
        public List<Factura> ObtenerTodasLasFacturas()
        {
            return listaFacturas;
        }

        // UPDATE - Actualizar una factura existente
        public bool ActualizarFactura(Factura factura)
        {
            if (factura == null)
                return false;

            var facturaExistente = listaFacturas.FirstOrDefault(f => f.Id == factura.Id);

            if (facturaExistente == null)
                return false;

            facturaExistente.ClienteInfo = factura.ClienteInfo;
            facturaExistente.Detalles = factura.Detalles;
            facturaExistente.Estado = factura.Estado;

            // Recalcular totales
            foreach (var detalle in facturaExistente.Detalles)
            {
                detalle.CalcularSubtotal();
            }
            facturaExistente.CalcularTotal();

            return true;
        }

        // DELETE - Anular factura (no se elimina, solo se cambia el estado)
        public bool AnularFactura(int id)
        {
            var factura = listaFacturas.FirstOrDefault(f => f.Id == id);

            if (factura == null)
                return false;

            factura.Estado = "Anulada";
            return true;
        }

        // SEARCH - Buscar facturas por nombre de cliente
        public List<Factura> BuscarFacturasPorCliente(string nombreCliente)
        {
            return listaFacturas
                .Where(f => f.ClienteInfo.Nombre.Contains(nombreCliente, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // SEARCH - Buscar facturas por rango de fechas
        public List<Factura> BuscarFacturasPorFecha(DateTime fechaInicio, DateTime fechaFin)
        {
            return listaFacturas
                .Where(f => f.FechaEmision >= fechaInicio && f.FechaEmision <= fechaFin)
                .ToList();
        }
    }
}
