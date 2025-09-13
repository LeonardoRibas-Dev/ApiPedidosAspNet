using ApiPedidos.Domain.Entities;

namespace ApiPedidos.Api.DTOs
{
    public class PedidoUpdateDto
    {
        public int ClienteId { get; set; }
        public DateTime DataPedido { get; set; }
        public decimal ValorTotal { get; set; }

        public Clientes Cliente { get; set; }
    }
}
