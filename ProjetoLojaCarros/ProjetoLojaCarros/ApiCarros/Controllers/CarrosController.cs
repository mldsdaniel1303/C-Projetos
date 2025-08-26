using Microsoft.AspNetCore.Mvc;
using ApiCarros.Models;

namespace ApiCarros.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarrosController : ControllerBase
    {
        private static readonly List<Carro> _carros = new()
        {
            new Carro(1, "Toyota", "Corolla", 2022, 120000m),
            new Carro(2, "Honda", "Civic", 2021, 115000m),
            new Carro(3, "Ford", "Ranger", 2023, 180000m)
        };

        [HttpGet]
        public ActionResult<IEnumerable<Carro>> GetAll()
        {
            return Ok(_carros);
        }

        [HttpGet("{id:int}")]
        public ActionResult<Carro> GetById(int id)
        {
            var carro = _carros.FirstOrDefault(c => c.Id == id);
            if (carro is null) return NotFound(new { message = "Carro não encontrado" });
            return Ok(carro);
        }

        [HttpPost]
        public ActionResult<Carro> Create(Carro carro)
        {
            var nextId = _carros.Any() ? _carros.Max(c => c.Id) + 1 : 1;
            var novo = carro with { Id = nextId };
            _carros.Add(novo);
            return CreatedAtAction(nameof(GetById), new { id = novo.Id }, novo);
        }
    }
}
