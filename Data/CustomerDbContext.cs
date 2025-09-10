using Microsoft.EntityFrameworkCore;
using WebAPIRepoExample.Models;

namespace WebAPIRepoExample.Data
{
    public class CustomerDbContext:DbContext
    {
        public CustomerDbContext(DbContextOptions<CustomerDbContext> options) : base(options)
        {

        }
        public DbSet<Customer> Customers {  get; set; }
    }
}
