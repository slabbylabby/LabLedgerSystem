using Microsoft.AspNetCore.Mvc;
using LabLedgerSystem.Domain.Entities;

namespace LabLedgerSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RequestsController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<Request>> GetRequests()
        {
            var requests = new List<Request>
            {
                new Request { Id = 107, Name = "Alice", Designation = "AI Engineer", DOJ = new DateOnly(1998, 11, 17), IsActive = true, CreatedOn = DateTime.Now },
                new Request { Id = 103, Name = "Bob", Designation = "Senior DevOps Engineer", DOJ = new DateOnly(1985, 1, 5), IsActive = true, CreatedOn = DateTime.Now },
                new Request { Id = 106, Name = "John", Designation = "Data Engineer", DOJ = new DateOnly(1995, 4, 17), IsActive = true, CreatedOn = DateTime.Now },
                new Request { Id = 104, Name = "Pop", Designation = "Associate Architect", DOJ = new DateOnly(1985, 6, 8), IsActive = false, CreatedOn = DateTime.Now },
                new Request { Id = 105, Name = "Ronald", Designation = "Senior Data Engineer", DOJ = new DateOnly(1991, 8, 23), IsActive = true, CreatedOn = DateTime.Now }
            };

            return Ok(requests);
        }

        [HttpGet("{id}")]
        public ActionResult<Request> GetRequest(int id)
        {
            var request = new Request
            {
                Id = id,
                Name = "Sample",
                Designation = "Engineer",
                DOJ = DateOnly.FromDateTime(DateTime.Now),
                IsActive = true,
                CreatedOn = DateTime.Now
            };

            return Ok(request);
        }

        [HttpPost]
        public ActionResult<Request> CreateRequest(Request request)
        {
            request.CreatedOn = DateTime.Now;
            // Add your creation logic here

            return CreatedAtAction(nameof(GetRequest), new { id = request.Id }, request);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateRequest(int id, Request request)
        {
            if (id != request.Id)
            {
                return BadRequest();
            }

            // Add your update logic here

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteRequest(int id)
        {
            // Add your delete logic here

            return NoContent();
        }
    }
}