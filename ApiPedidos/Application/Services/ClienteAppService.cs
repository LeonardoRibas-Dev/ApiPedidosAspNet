using ApiPedidos.Api.DTOs;
using ApiPedidos.Application.Interfaces;
using ApiPedidos.Domain.Entities;
using ApiPedidos.Domain.Exceptions;

namespace ApiPedidos.Application.Services
{
    public class ClienteAppService : IClienteAppService
    {
        private readonly IClienteRepository _repository;

        public ClienteAppService(IClienteRepository repository)
        {
            _repository = repository;
        }

        public ClienteDto CriarCliente(ClienteCreateDto dto)
        {
            if (_repository.EmailExists(dto.Email))
                throw new BusinessException("E-mail já cadastrado");

            var cliente = new Clientes(dto.Nome, dto.Email, dto.Telefone, dto.DataNascimento);
            var clienteCriado = _repository.Add(cliente);

            return MapToDto(clienteCriado);
        }

        public ClienteDto AtualizarCliente(int id, ClienteUpdateDto dto)
        {
            var cliente = _repository.GetById(id) ?? throw new Exception("Cliente não encontrado");

            if (!string.IsNullOrWhiteSpace(dto.Email) && _repository.EmailExists(dto.Email, id))
                throw new Exception("E-mail já cadastrado");

            cliente.Atualizar(dto.Nome, dto.Email, dto.Telefone);
            var clienteAtualizado = _repository.Update(cliente);

            return MapToDto(clienteAtualizado);
        }

        public void DeletarCliente(int id)
        {
            var cliente = _repository.GetById(id) ?? throw new Exception("Cliente não encontrado");
            _repository.Delete(cliente);
        }

        public ClienteDto GetById(int id)
        {
            var cliente = _repository.GetById(id) ?? throw new Exception("Cliente não encontrado");
            return MapToDto(cliente);
        }

        public IEnumerable<ClienteDto> GetAll()
        {
            return _repository.GetAll().Select(MapToDto);
        }

        private ClienteDto MapToDto(Clientes cliente) => new ClienteDto
        {
            Id = cliente.Id,
            Nome = cliente.Nome,
            Email = cliente.Email,
            Telefone = cliente.Telefone,
            DataNascimento = cliente.DataNascimento
        };
    }
}
