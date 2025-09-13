using ApiPedidos.Api.DTOs;

namespace ApiPedidos.Application.Interfaces
{
    public interface IPedidoVeiculosAppService
    {
        PedidoVeiculosDto CriarPedidoVeiculos(PedidoVeiculosCreateDto dto);
        PedidoVeiculosDto AtualizarPedidoVeiculos(int id, PedidoVeiculosUpdateDto dto);
        void DeletarPedidoVeiculos(int id);
        PedidoVeiculosDto GetById(int id);
        IEnumerable<PedidoVeiculosDto> GetAll();

    }
}
