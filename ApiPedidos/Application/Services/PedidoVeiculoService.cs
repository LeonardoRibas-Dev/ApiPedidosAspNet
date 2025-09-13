using ApiPedidos.Api.DTOs;
using ApiPedidos.Application.Interfaces;
using ApiPedidos.Domain.Entities;

namespace ApiPedidos.Application.Services
{
    public class PedidoVeiculoService : IPedidoVeiculosAppService
    {
        private readonly IPedidoVeiculosRepository _repository;

        public PedidoVeiculoService(IPedidoVeiculosRepository repository)
        {
            _repository = repository;
        }

        public PedidoVeiculosDto CriarPedidoVeiculos(PedidoVeiculosCreateDto dto)
        {
            var pedidoVeiculo = new PedidoVeiculos(dto.PedidoId, dto.VeiculoId, dto.PrecoUnitario, dto.Quantidade);
            var criado = _repository.Add(pedidoVeiculo);

            return MapToDto(criado);
        }

        public PedidoVeiculosDto AtualizarPedidoVeiculos(int id, PedidoVeiculosUpdateDto dto)
        {
            var pedidoVeiculo = _repository.GetById(id) ?? throw new Exception("PedidoVeiculo não encontrado");

            pedidoVeiculo.Atualizar(dto.PedidoId, dto.VeiculoId, dto.PrecoUnitario, dto.Quantidade);
            var atualizado = _repository.Update(pedidoVeiculo);

            return MapToDto(atualizado);
        }

        public void DeletarPedidoVeiculos(int id)
        {
            var pedidoVeiculo = _repository.GetById(id) ?? throw new Exception("PedidoVeiculo não encontrado");
            _repository.Delete(pedidoVeiculo);
        }

        public PedidoVeiculosDto GetById(int id)
        {
            var pedidoVeiculo = _repository.GetById(id) ?? throw new Exception("PedidoVeiculo não encontrado");
            return MapToDto(pedidoVeiculo);
        }

        public IEnumerable<PedidoVeiculosDto> GetAll()
        {
            return _repository.GetAll().Select(MapToDto);
        }

        private PedidoVeiculosDto MapToDto(PedidoVeiculos pv) => new PedidoVeiculosDto
        {
            Id = pv.Id,
            PedidoId = pv.PedidoId,
            VeiculoId = pv.VeiculoId,
            Quantidade = pv.Quantidade
        };
    }
}
