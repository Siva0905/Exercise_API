using Microsoft.EntityFrameworkCore;
using WebAPIRepoExample.Data;
using WebAPIRepoExample.Models;

namespace WebAPIRepoExample.Repos
{
    public class CustomerRepo : ICustomerRepo
    {
        private readonly CustomerDbContext _context;

        public CustomerRepo(CustomerDbContext context)
        {
            _context = context;
        }
        public async Task Add(Customer customer)
        {
            await _context.Customers.AddAsync(customer);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteById(int id)
        {
            var customer = await GetById(id);
            if(customer != null)
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Customer>> GetAll()
        {
            return await _context.Customers.ToListAsync(); 
        }

        public async Task<Customer> GetById(int id)
        {
            return await _context.Customers.SingleOrDefaultAsync(c => c.Id == id );
        }

        public async Task Update(Customer customer)
        {
            _context.Customers.Update(customer);
            await _context.SaveChangesAsync();
        }
    }
}
