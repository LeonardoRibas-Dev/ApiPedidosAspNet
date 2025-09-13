using ApiPedidos.Application.Interfaces;
using ApiPedidos.Domain.Entities;
using ApiPedidos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ApiPedidos.Infrastructure.Repositories
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly ApiPedidosDbContext _context;

        public PedidoRepository(ApiPedidosDbContext context)
        {
            _context = context;
        }

        public Pedidos Add(Pedidos pedido)
        {
            _context.Pedidos.Add(pedido);
            _context.SaveChanges();
            return pedido;
        }

        public void Delete(Pedidos pedido)
        {
            _context.Pedidos.Remove(pedido);
            _context.SaveChanges();
        }

        public IEnumerable<Pedidos> GetAll()
        {
            return _context.Pedidos.AsNoTracking().ToList();
        }

        public Pedidos GetById(int id)
        {
            return _context.Pedidos.Find(id);
        }

        public Pedidos Update(Pedidos pedido)
        {
            _context.Pedidos.Update(pedido);
            _context.SaveChanges();
            return pedido;
        }
    }
}
