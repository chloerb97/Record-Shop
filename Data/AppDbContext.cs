using Microsoft.EntityFrameworkCore;
using Record_Shop.Model;

namespace RecordShop.API.Data
    {
        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options)
                : base(options)
            {
            }

        public DbSet<Album> Albums { get; set; }

        }
    }

