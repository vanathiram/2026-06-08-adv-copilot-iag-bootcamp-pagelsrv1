using Microsoft.AspNetCore.Mvc;
using WrightBrothersApi.Models;

namespace WrightBrothersApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PlanesController : ControllerBase
    {
        private readonly ILogger<PlanesController> _logger;

        public PlanesController(ILogger<PlanesController> logger)
        {
            _logger = logger;
        }

        private static readonly List<Plane> Planes = new List<Plane>
        {
            new Plane
            {
                Id = 1,
                Name = "Wright Flyer",
                Year = 1903,
                Description = "The first successful heavier-than-air powered aircraft.",
                RangeInKm = 12,
                Image = "https://upload.wikimedia.org/wikipedia/commons/8/8d/Wright_Flyer.jpg"
            },
            new Plane
            {
                Id = 2,
                Name = "Wright Flyer II",
                Year = 1904,
                Description = "A refinement of the original Flyer with better performance.",
                RangeInKm = 24,
                Image = "https://upload.wikimedia.org/wikipedia/commons/7/7b/Wright_Flyer_II.jpg"
            },
            new Plane
            {
                Id = 3,
                Name = "Wright Model A",
                Year = 1908,
                Description = "The first commercially successful airplane.",
                RangeInKm = 40
            },
        };

        [HttpGet]
        public ActionResult<List<Plane>> GetAll()
        {
            _logger.LogInformation("GET all ✈✈✈ NO PARAMS ✈✈✈");

            return Ok(Planes);
        }

        [HttpGet("{id}")]
        public ActionResult<Plane> GetById(int id)
        {
            var plane = Planes.ElementAt(id);
            
            if (plane == null)
            {
                return NotFound();
            }

            return Ok(plane);
        }

        [HttpPost]
        public ActionResult<Plane> Post(Plane plane)
        {
            
            if(plane == null)
            {
                return BadRequest();
            }

            Planes.Add(plane);

            return CreatedAtAction(nameof(GetById), new { id = plane.Id }, plane);
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, Plane plane)
        {
            if (id != plane.Id)
            {
                return BadRequest();
            }

            var existingPlane = Planes.Find(p => p.Id == id);

            if (existingPlane == null)
            {
                return NotFound();
            }

            existingPlane.Name = plane.Name;
            existingPlane.Year = plane.Year;
            existingPlane.Description = plane.Description;
            existingPlane.RangeInKm = plane.RangeInKm;
            existingPlane.Image = plane.Image;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var plane = Planes.Find(p => p.Id == id);

            if (plane == null)
            {
                return NotFound();
            }

            Planes.Remove(plane);

            return NoContent();
        }

        [HttpGet("year/{year}")]
        public ActionResult<List<Plane>> GetByYear(int year)
        {
            var planes = Planes.FindAll(p => p.Year == year);

            if (planes == null)
            {
                return NotFound();
            }

            return Ok(planes);
        }

        [HttpGet("range/{range}")]
        public ActionResult<List<Plane>> GetByRange(int range)
        {
            var planes = Planes.FindAll(p => p.RangeInKm == range);

            if (planes == null)
            {
                return NotFound();
            }

            return Ok(planes);
        }

        [HttpGet("range/{min}/{max}")]
        public ActionResult<List<Plane>> GetByRange(int min, int max)
        {
            var planes = Planes.FindAll(p => p.RangeInKm >= min && p.RangeInKm <= max);

            if (planes == null)
            {
                return NotFound();
            }

            return Ok(planes);
        }
    }
}
