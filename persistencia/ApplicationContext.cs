using System;
using Microsoft.EntityFrameworkCore;
using dominio;

namespace persistencia
{
    public class ApplicationContext : DbContext
    {
        private const string connectionString = @"Data Source=localhost\SQLEXPRESS02;Initial Catalog=vehiculoDB;Integrated Security=True;";

        public DbSet<Clientes> clientes { get; set; }
        public DbSet<TipoDocumento> tipoDocumento { get; set; }
        public DbSet<Tecnicos> tecnicos { get; set; }
        public DbSet<OrdenesTrabajo> ordenesTrabajo { get; set; }
        public DbSet<TipoVehiculo> tipoVehiculo { get; set; }
        public DbSet<Trabajo> trabajo { get; set; }
        public DbSet<Vehiculo> vehiculos { get; set; }
         public DbSet<Repuesto> repuesto { get; set; }

        public ApplicationContext() { }

        public ApplicationContext(DbContextOptions<ApplicationContext> options)
        : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(connectionString);
        }

    }
}
