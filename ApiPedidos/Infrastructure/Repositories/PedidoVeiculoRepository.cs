using ApiPedidos.Application.Interfaces;
using ApiPedidos.Domain.Entities;
using ApiPedidos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ApiPedidos.Infrastructure.Repositories
{
    public class PedidoVeiculoRepository : IPedidoVeiculosRepository
    {
        private readonly ApiPedidosDbContext _context;

        public PedidoVeiculoRepository(ApiPedidosDbContext context)
        {
            _context = context;
        }

        public PedidoVeiculos Add(PedidoVeiculos pedidoVeiculo)
        {
            _context.PedidoVeiculos.Add(pedidoVeiculo);
            _context.SaveChanges();
            return pedidoVeiculo;
        }

        public void Delete(PedidoVeiculos pedidoVeiculo)
        {
            _context.PedidoVeiculos.Remove(pedidoVeiculo);
            _context.SaveChanges();
        }

        public IEnumerable<PedidoVeiculos> GetAll()
        {
            return _context.PedidoVeiculos.AsNoTracking().ToList();
        }

        public PedidoVeiculos GetById(int id)
        {
            return _context.PedidoVeiculos.Find(id);
        }

        public PedidoVeiculos Update(PedidoVeiculos pedidoVeiculo)
        {
            _context.PedidoVeiculos.Update(pedidoVeiculo);
            _context.SaveChanges();
            return pedidoVeiculo;
        }
    }

}