using ApiPedidos.Domain.Entities;

namespace ApiPedidos.Application.Interfaces
{
    public interface IPedidoVeiculosRepository
    {
        PedidoVeiculos Add(PedidoVeiculos pedidoVeiculos);
        PedidoVeiculos Update(PedidoVeiculos pedidoVeiculos);
        void Delete(PedidoVeiculos pedidoVeiculos);
        PedidoVeiculos GetById(int id);
        IEnumerable<PedidoVeiculos> GetAll();
    }
}
