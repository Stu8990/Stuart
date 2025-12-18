using System.Runtime.Serialization;

namespace Stuart.Models
{
    [DataContract]
    public class Factura
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public string NumeroFactura { get; set; }

        [DataMember]
        public Cliente ClienteInfo { get; set; }

        [DataMember]
        public DateTime FechaEmision { get; set; }

        [DataMember]
        public List<Detalle> Detalles { get; set; }

        [DataMember]
        public decimal Total { get; set; }

        [DataMember]
        public string Estado { get; set; }

        public Factura()
        {
            Detalles = new List<Detalle>();
        }

        // Método para calcular el total de la factura
        public void CalcularTotal()
        {
            Total = Detalles.Sum(d => d.Subtotal);
        }
    }

    [DataContract]
    public class Cliente
    {
        [DataMember]
        public string Nombre { get; set; }

        [DataMember]
        public string NIT { get; set; }

        [DataMember]
        public string DUI { get; set; }

        [DataMember]
        public Direccion DireccionCliente { get; set; }
    }

    [DataContract]
    public class Direccion
    {
        [DataMember]
        public string Calle { get; set; }

        [DataMember]
        public string Ciudad { get; set; }

        [DataMember]
        public string Departamento { get; set; }

        [DataMember]
        public string CodigoPostal { get; set; }
    }
}
