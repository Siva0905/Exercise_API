using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPIRepoExample.Models;
using WebAPIRepoExample.Repos;

namespace WebAPIRepoExample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerRepo _repo;

        public CustomerController(ICustomerRepo repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Customer>>> Get()
        {
            var result = await _repo.GetAll();
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Customer>> GetById(int id)
        {
            var result = await _repo.GetById(id);
            if(result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }
        [HttpPost]
        public async Task<ActionResult<Customer>> Post(Customer customer)
        {
            await _repo.Add(customer);
            return CreatedAtAction(nameof(Get), new { id = customer.Id }, customer);
        }
        [HttpPut]
        public async Task<ActionResult<Customer>> Put(int id,Customer customer)
        {
            if(id != customer.Id)
            {
                return BadRequest();
            }
            await _repo.Update(customer);
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _repo.DeleteById(id); 
            return Ok("Deleted");
        }

    }
}
