namespace ApiPedidos.Domain.Entities
{
    public class PedidoVeiculos
    {
        public int Id { get; private set; }
        public int PedidoId { get; private set; }
        public int VeiculoId { get; private set; }
        public int Quantidade { get; private set; }
        public decimal PrecoUnitario { get; private set; }
        public Pedidos Pedido { get; private set; }
        public Veiculos Veiculo { get; private set; }

        public PedidoVeiculos(int pedidoId, int veiculoId, decimal precoUnitario, int quantidade)
        {
            PedidoId = pedidoId;
            VeiculoId = veiculoId;
            PrecoUnitario = precoUnitario;
            Quantidade = quantidade;

        }

        public void Atualizar(int pedidoId, int veiculoId, decimal precoUnitario, int quantidade)
        {
            PedidoId = pedidoId;
            VeiculoId = veiculoId;
            PrecoUnitario = precoUnitario;
            Quantidade = quantidade;

        }

        public void Validar(Pedidos pedidoId, Veiculos veiculoId, decimal precoUnitario, int quantidade)
        {
            if (pedidoId == null)
                throw new ArgumentNullException("Pedido inválido");
            if (veiculoId == null)
                throw new ArgumentNullException("Veículo inválido");
            if (precoUnitario < 1)
                throw new ArgumentNullException("Preço inválido");
            if (quantidade < 1)
                throw new ArgumentOutOfRangeException("Quantidade inválida");
        }

    }
}
