using ApiPedidos.Api.DTOs;

namespace ApiPedidos.Application.Interfaces
{
    public interface IVeiculoAppService
    {
        VeiculoDto CriarVeiculo(VeiculoCreateDto dto);
        VeiculoDto AtualizarVeiculo(int Id, VeiculoUpdateDto dto);
        void DeletarVeiculo(int Id);
        VeiculoDto GetById(int Id);
        IEnumerable<VeiculoDto> GetAll();
    }
}
