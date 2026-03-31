using Microsoft.EntityFrameworkCore;

namespace TicketVendorMachine_Demo.Models
{
    public class TVMContext : DbContext
    {
        public TVMContext(DbContextOptions<TVMContext> options) : base(options) { }
        public DbSet<TicketTransaction> TicketTransactions { get; set; }
    }
}