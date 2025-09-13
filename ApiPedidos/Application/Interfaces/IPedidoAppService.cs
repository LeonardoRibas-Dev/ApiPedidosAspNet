using ApiPedidos.Api.DTOs;

namespace ApiPedidos.Application.Interfaces
{
    public interface IPedidoAppService
    {
        PedidoDto CriarPedido(PedidoCreateDto dto);
        PedidoDto AtualizarPedido(int id, PedidoUpdateDto dto);
        void DeletarPedido(int id);
        PedidoDto GetById(int id);
        IEnumerable<PedidoDto> GetAll();
    }
}
