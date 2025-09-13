using ApiPedidos.Api.DTOs;
using ApiPedidos.Application.Interfaces;
using ApiPedidos.Domain.Entities;
using ApiPedidos.Domain.Exceptions;

namespace ApiPedidos.Application.Services
{
    public class VeiculoAppService : IVeiculoAppService
    {
        private readonly IVeiculoRepository _repository;

        public VeiculoAppService(IVeiculoRepository repository)
        {
            _repository = repository;
        }

        public VeiculoDto CriarVeiculo(VeiculoCreateDto dto)
        {
            var veiculo = new Veiculos(dto.Marca, dto.Modelo, dto.Ano, dto.Preco);
            var veiculoCriado = _repository.Add(veiculo);

            return MapToDto(veiculoCriado);
        }

        public VeiculoDto AtualizarVeiculo(int id, VeiculoUpdateDto dto)
        {
            var veiculo = _repository.GetById(id) ?? throw new Exception("Veículo não encontrado");

            veiculo.Atualizar(dto.Marca, dto.Modelo, dto.Ano, dto.Preco);
            var veiculoAtualizado = _repository.Update(veiculo);

            return MapToDto(veiculoAtualizado);
        }

        public void DeletarVeiculo(int id)
        {
            var veiculo = _repository.GetById(id) ?? throw new Exception("Veículo não encontrado");
            _repository.Delete(veiculo);
        }

        public VeiculoDto GetById(int id)
        {
            var veiculo = _repository.GetById(id) ?? throw new Exception("Veículo não encontrado");
            return MapToDto(veiculo);
        }

        public IEnumerable<VeiculoDto> GetAll()
        {
            return _repository.GetAll().Select(MapToDto);
        }

        private VeiculoDto MapToDto(Veiculos veiculo) => new VeiculoDto
        {
            Id = veiculo.Id,
            Marca = veiculo.Marca,
            Modelo = veiculo.Modelo,
            Ano = veiculo.AnoFabricacao,
            Preco = veiculo.Preco
        };
    }
}
