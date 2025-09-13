using ApiPedidos.Api.DTOs;
using ApiPedidos.Application.Interfaces;
using ApiPedidos.Domain.Entities;

namespace ApiPedidos.Application.Services
{
    public class PedidoService : IPedidoAppService
    {
        private readonly IPedidoRepository _repository;

        public PedidoService(IPedidoRepository repository)
        {
            _repository = repository;
        }

        public PedidoDto CriarPedido(PedidoCreateDto dto)
        {
            var pedido = new Pedidos(dto.ClienteId, dto.DataPedido, dto.ValorTotal);
            var pedidoCriado = _repository.Add(pedido);

            return MapToDto(pedidoCriado);
        }

        public PedidoDto AtualizarPedido(int id, PedidoUpdateDto dto)
        {
            var pedido = _repository.GetById(id) ?? throw new Exception("Pedido não encontrado");

            pedido.Atualizar(dto.ClienteId, dto.DataPedido, dto.ValorTotal);
            var pedidoAtualizado = _repository.Update(pedido);

            return MapToDto(pedidoAtualizado);
        }

        public void DeletarPedido(int id)
        {
            var pedido = _repository.GetById(id) ?? throw new Exception("Pedido não encontrado");
            _repository.Delete(pedido);
        }

        public PedidoDto GetById(int id)
        {
            var pedido = _repository.GetById(id) ?? throw new Exception("Pedido não encontrado");
            return MapToDto(pedido);
        }

        public IEnumerable<PedidoDto> GetAll()
        {
            return _repository.GetAll().Select(MapToDto);
        }

        private PedidoDto MapToDto(Pedidos pedido) => new PedidoDto
        {
            ClienteId = pedido.ClienteId,
            DataPedido = pedido.DataPedido,
            ValorTotal = pedido.ValorTotal,
        };
    }

}
