using ApiPedidos.Application.Interfaces;
using ApiPedidos.Domain.Entities;
using ApiPedidos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ApiPedidos.Infrastructure.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly ApiPedidosDbContext _context;

        public ClienteRepository(ApiPedidosDbContext context)
        {
            _context = context;
        }

        public Clientes Add(Clientes clientes)
        {
            _context.Clientes.Add(clientes);
            _context.SaveChanges();
            return clientes;
        }

        public void Delete(Clientes cliente)
        {
            _context.Clientes.Remove(cliente);
            _context.SaveChanges();
        }

        public bool EmailExists(string email, int? excludeId = null)
        {
            return _context.Clientes.Any(c => c.Email == email && c.Id != excludeId);
        }

        public IEnumerable<Clientes> GetAll()
        {
            return _context.Clientes.AsNoTracking().ToList();
        }

        public Clientes GetById(int id)
        {
            return _context.Clientes.Find(id);
        }

        public Clientes Update(Clientes cliente)
        {
            _context.Clientes.Update(cliente);
            _context.SaveChanges();
            return cliente;
        }
    }
}
