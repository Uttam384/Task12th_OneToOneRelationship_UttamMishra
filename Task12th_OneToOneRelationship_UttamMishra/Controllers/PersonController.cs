using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task12th_OneToOneRelationship_UttamMishra.Data;
using Task12th_OneToOneRelationship_UttamMishra.Models;

namespace Task12th_OneToOneRelationship_UttamMishra.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PersonController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePersonWithPassport()
        {
            var person = new Person
            {
                Name = "John Doe",
                Passport = new Passport
                {
                    PassportNumber = "A12345678",
                    IssueDate = DateTime.Now,
                    ExpiryDate = DateTime.Now.AddYears(10)
                }
            };

            _context.People.Add(person);
            await _context.SaveChangesAsync();

            return Ok(person);
        }

        [HttpGet]
        public async Task<IActionResult> GetPeopleWithPassports()
        {
            var people = await _context.People
                .Include( p => p.Passport)
                .ToListAsync();

            return Ok(people);
        }
    }
}
