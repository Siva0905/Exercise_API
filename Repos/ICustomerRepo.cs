using WebAPIRepoExample.Models;

namespace WebAPIRepoExample.Repos
{
    public interface ICustomerRepo
    {
        Task<IEnumerable<Customer>> GetAll();
        Task<Customer> GetById(int id);
        Task Add(Customer customer);
        Task Update(Customer customer);
        Task DeleteById(int id);
    }
}
