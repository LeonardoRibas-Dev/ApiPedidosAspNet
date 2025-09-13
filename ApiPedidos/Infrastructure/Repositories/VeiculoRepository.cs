using ApiPedidos.Application.Interfaces;
using ApiPedidos.Domain.Entities;
using ApiPedidos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ApiPedidos.Infrastructure.Repositories
{
    public class VeiculoRepository : IVeiculoRepository
    {
        private readonly ApiPedidosDbContext _context;

        public VeiculoRepository(ApiPedidosDbContext context)
        {
            _context = context;
        }

        public Veiculos Add(Veiculos veiculos)
        {
            _context.Veiculos.Add(veiculos);
            _context.SaveChanges();
            return veiculos;
        }

        public void Delete(Veiculos veiculos)
        {
            _context.Veiculos.Remove(veiculos);
            _context.SaveChanges(); 
        }

        public IEnumerable<Veiculos> GetAll()
        {
            return _context.Veiculos.AsNoTracking().ToList();
        }

        public Veiculos GetById(int id)
        {
            return _context.Veiculos.Find(id);
        }

        public Veiculos Update(Veiculos veiculos)
        {
            _context.Veiculos.Update(veiculos);
            _context.SaveChanges();
            return veiculos;
        }
    }
}
