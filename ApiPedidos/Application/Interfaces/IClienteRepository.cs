using ApiPedidos.Domain.Entities;

namespace ApiPedidos.Application.Interfaces
{
    public interface IClienteRepository
    {
        Clientes Add(Clientes clientes);
        Clientes Update(Clientes clientes);
        void Delete(Clientes clientes);
        Clientes GetById(int id);
        IEnumerable<Clientes> GetAll();
        bool EmailExists(string email, int? excludeId = null);
    }
}
