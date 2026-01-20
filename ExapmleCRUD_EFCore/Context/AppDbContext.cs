using ExapmleCRUD_EFCore.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExapmleCRUD_EFCore.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }

        public DbSet<Category> Categories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=LENOVOSLIM3\\SQLEXPRESS01;Database=ExampleCRUD_EFCore;Trusted_Connection=true;TrustServerCertificate=true");
        }
    }
}
