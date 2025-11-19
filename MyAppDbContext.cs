using Microsoft.EntityFrameworkCore;
using SernoTicket.Models;

namespace SernoTicket.Data
{
    public class MyAppDbContext : DbContext
    {
        public MyAppDbContext(DbContextOptions<MyAppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Ticket> Tickets { get; set; } = null!;
    }
}
