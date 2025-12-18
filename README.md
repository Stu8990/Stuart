# Proyecto Stuart - Sistema de Facturación SOAP

Sistema de gestión de facturas implementado con servicios SOAP usando CoreWCF y .NET 8.0 con Programación Orientada a Objetos.

## Estructura del Proyecto

```
Stuart/
├── Models/
│   ├── Factura.cs          # Modelo principal de Factura con Cliente y Dirección
│   └── Detalle.cs          # Modelo de Detalle con Producto
├── Services/
│   ├── IFacturaService.cs  # Interfaz del servicio (Contrato SOAP)
│   └── FacturaService.cs   # Implementación del servicio
├── Program.cs              # Configuración de la aplicación
├── Stuart.csproj           # Archivo de proyecto
└── appsettings.json        # Configuración
```

## Características POO Implementadas

- **Encapsulación**: Propiedades con DataMember para serialización SOAP
- **Abstracción**: Interfaz IFacturaService define el contrato
- **Métodos de negocio**: CalcularTotal() y CalcularSubtotal()
- **Composición**: Factura contiene Cliente, Dirección y Lista de Detalles

## Modelos

### Factura
- Id, NumeroFactura, FechaEmision
- ClienteInfo (Cliente completo)
- Detalles (Lista de productos)
- Total, Estado

### Detalle
- ProductoInfo, Cantidad, PrecioUnitario
- Subtotal (incluye IVA 13%)
- Método: CalcularSubtotal()

## Operaciones del Servicio

1. **CrearFactura**: Recibe Factura + Lista de Detalles
2. **ObtenerFactura**: Consultar por ID
3. **ObtenerTodasLasFacturas**: Listar todas
4. **ActualizarFactura**: Modificar factura existente
5. **AnularFactura**: Cambiar estado a "Anulada"
6. **BuscarFacturasPorCliente**: Filtrar por nombre
7. **BuscarFacturasPorFecha**: Filtrar por rango de fechas

## Cómo Ejecutar

```bash
# Restaurar dependencias
dotnet restore

# Compilar el proyecto
dotnet build

# Ejecutar el servicio
dotnet run
```

El servicio estará disponible en: `http://localhost:5000`

## Endpoints SOAP

- **Servicio**: `http://localhost:5000/FacturaService.svc`
- **WSDL**: `http://localhost:5000/FacturaService.svc?wsdl`

## Probar el Servicio

Puedes probar el servicio usando:
- **SoapUI**: Importar el WSDL
- **Postman**: Configurar solicitud SOAP
- **Cliente .NET**: Agregar referencia de servicio

## Ejemplo de Datos Precargados

El servicio incluye 3 facturas de prueba con diferentes clientes, productos y estados.
