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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Album>().HasData(
                new Album { Id = 1, Title = "Donuts", Artist = "J Dilla", Genre = "HipHop", ReleaseYear = 2006, Stock = 10 },
                new Album { Id = 2, Title = "Baduizm", Artist = "Erykah Badu", Genre = "NeoSoul", ReleaseYear = 1997, Stock = 5 },
                new Album { Id = 3, Title = "Rumours", Artist = "Fleetwood Mac", Genre = "Pop Rock", ReleaseYear = 1977, Stock = 8 },
                new Album { Id = 4, Title = "What's Going On?", Artist = "Marvin Gaye", Genre = "Soul", ReleaseYear = 1971, Stock = 13 }
            );
        }
    }
}
    

