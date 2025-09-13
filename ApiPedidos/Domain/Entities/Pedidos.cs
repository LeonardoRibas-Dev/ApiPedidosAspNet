namespace ApiPedidos.Domain.Entities
{
    public class Pedidos
    {
        public int Id { get; private set; }
        public int ClienteId { get; private set; }
        public DateTime DataPedido { get; private set; }
        public decimal ValorTotal { get; private set; }
        public Clientes Cliente { get; private set; }

        public Pedidos (int clienteId, DateTime dataPedido, decimal valorTotal)
        {
            Validar(clienteId, dataPedido, valorTotal);
            ClienteId = clienteId;
            DataPedido = dataPedido;
            ValorTotal = valorTotal;
        }

        public void Atualizar(int clienteId, DateTime dataPedido, decimal valorTotal)
        {
            Validar(clienteId, dataPedido, valorTotal);

            ClienteId = clienteId;
            DataPedido = dataPedido;
            ValorTotal = valorTotal;

        }

        private void Validar(int clienteId, DateTime dataPedido, decimal valorTotal)
        {
            if (clienteId == null)
                throw new ArgumentException("Cliente inválido");
            if (dataPedido == default)
                throw new ArgumentException("Data inválida");
            if (valorTotal < 1)
                throw new ArgumentException("Valor Total inválido");
        }
    }
}
