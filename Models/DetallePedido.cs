namespace MiProyectoEF.Models
{
    public class DetallePedido
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public int PedidoId { get; set; }
        public Pedido? Pedido { get; set; }
        public Producto? Producto { get; set; }
        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }
        public decimal Subtotal { get; set; }
    }
}
