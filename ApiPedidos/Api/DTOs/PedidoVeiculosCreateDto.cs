using ApiPedidos.Domain.Entities;

namespace ApiPedidos.Api.DTOs
{
    public class PedidoVeiculosCreateDto
    {
        public int PedidoId { get; set; }
        public int VeiculoId { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public Pedidos Pedido { get; set; }
        public Veiculos Veiculo { get; set; }
    }
}
