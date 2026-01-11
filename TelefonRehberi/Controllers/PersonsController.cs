using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TelefonRehberi.Data;
using TelefonRehberi.Models;

namespace TelefonRehberi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonsController : ControllerBase
    {
        private readonly PhoneDirectory _context;

        public PersonsController(PhoneDirectory context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var persons = await _context.Persons.ToListAsync();
            return Ok(persons);
        }

        [HttpPost]
        public async Task<IActionResult> AddPerson([FromBody] Person newPerson)
        {
            _context.Persons.Add(newPerson);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = newPerson.Id }, new { Id = newPerson.Id });
        }



        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePerson(int id)
        {
            var person = await _context.Persons.FindAsync(id);
            if (person == null)
                return NotFound();

            _context.Persons.Remove(person);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
