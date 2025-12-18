using System.Runtime.Serialization;

namespace Stuart.Models
{
    [DataContract]
    public class Detalle
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public int FacturaId { get; set; }

        [DataMember]
        public Producto ProductoInfo { get; set; }

        [DataMember]
        public int Cantidad { get; set; }

        [DataMember]
        public decimal PrecioUnitario { get; set; }

        [DataMember]
        public decimal Subtotal { get; set; }

        [DataMember]
        public decimal IVA { get; set; }

        // Método para calcular el subtotal
        public void CalcularSubtotal()
        {
            Subtotal = Cantidad * PrecioUnitario;
            IVA = Subtotal * 0.13m; // IVA del 13% en El Salvador
            Subtotal += IVA;
        }
    }

    [DataContract]
    public class Producto
    {
        [DataMember]
        public string Codigo { get; set; }

        [DataMember]
        public string Nombre { get; set; }

        [DataMember]
        public string Descripcion { get; set; }

        [DataMember]
        public string Categoria { get; set; }
    }
}
