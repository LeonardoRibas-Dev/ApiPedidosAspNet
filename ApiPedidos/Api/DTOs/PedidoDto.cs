using ApiPedidos.Domain.Entities;

namespace ApiPedidos.Api.DTOs
{
    public class PedidoDto
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public DateTime DataPedido { get; set; }
        public decimal ValorTotal { get; set; }

        public Clientes Cliente { get; set; }
    }
}
