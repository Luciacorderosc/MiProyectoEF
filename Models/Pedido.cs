using Mono.TextTemplating;

namespace MiProyectoEF.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = "Pendiente";
        public decimal Total { get; set; }
        public List<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();

    }
}
