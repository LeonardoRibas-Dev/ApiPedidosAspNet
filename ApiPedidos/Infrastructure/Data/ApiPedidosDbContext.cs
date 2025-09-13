using ApiPedidos.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiPedidos.Infrastructure.Data
{
    public class ApiPedidosDbContext : DbContext 
    {
        public ApiPedidosDbContext(DbContextOptions<ApiPedidosDbContext> options) : base(options) { }

        public DbSet<Clientes> Clientes { get; set; }
        public DbSet<Veiculos> Veiculos { get; set; }
        public DbSet<Pedidos> Pedidos { get; set; }
        public DbSet<PedidoVeiculos> PedidoVeiculos { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Clientes>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Nome).IsRequired().HasMaxLength(150);
                entity.Property(c => c.Email).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Telefone).IsRequired().HasMaxLength(20);
                entity.Property(c => c.DataNascimento).IsRequired();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
