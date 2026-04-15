using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using U2P3_PetsAPI.Models.Pets;

namespace U2P3_PetsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PetController : Controller
    {
        private readonly PetsContext _context;

        public PetController(PetsContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        // GET
        [HttpGet]
        public IActionResult Get()
        {
            var pets = _context.Pets.ToList();
            return Ok(pets);
        }

        // POST
        [HttpPost]
        public IActionResult Post([FromBody] Pet pet)
        {
            _context.Pets.Add(pet);
            _context.SaveChanges();
            return Ok(pet);
        }

        // PUT
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Pet pet)
        {
            var existing = _context.Pets.Find(id);

            if (existing == null)
                return NotFound();

            existing.Name = pet.Name;
            existing.Species = pet.Species;
            existing.Breed = pet.Breed;
            existing.BirthDate = pet.BirthDate;
            existing.OwnerId = pet.OwnerId;

            _context.SaveChanges();

            return Ok(existing);
        }
    }
}