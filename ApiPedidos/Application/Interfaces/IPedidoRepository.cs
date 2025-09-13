using ApiPedidos.Domain.Entities;

namespace ApiPedidos.Application.Interfaces
{
    public interface IPedidoRepository
    {
        Pedidos Add(Pedidos pedidos);
        Pedidos Update(Pedidos pedidos);
        void Delete(Pedidos pedidos);
        Pedidos GetById(int id);
        IEnumerable<Pedidos> GetAll();
    }
}
