using ApiPedidos.Api.DTOs;

namespace ApiPedidos.Application.Interfaces
{
    public interface IClienteAppService
    {
        ClienteDto CriarCliente(ClienteCreateDto dto);
        ClienteDto AtualizarCliente(int id, ClienteUpdateDto dto);
        void DeletarCliente(int id);
        ClienteDto GetById(int id);
        IEnumerable<ClienteDto> GetAll();
    }
}
