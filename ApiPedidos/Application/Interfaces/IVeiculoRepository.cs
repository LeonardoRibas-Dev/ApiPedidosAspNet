using ApiPedidos.Domain.Entities;

namespace ApiPedidos.Application.Interfaces
{
    public interface IVeiculoRepository
    {
        Veiculos Add(Veiculos veiculos);
        Veiculos Update (Veiculos veiculos);
        void Delete(Veiculos veiculos);
        Veiculos GetById(int id);
        IEnumerable<Veiculos> GetAll();
    }
}
