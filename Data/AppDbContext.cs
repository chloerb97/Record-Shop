using Microsoft.EntityFrameworkCore;

    namespace RecordShop.API.Data
    {
        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options)
                : base(options)
            {
            }

      
        }
    }

