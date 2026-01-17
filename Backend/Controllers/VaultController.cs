using Microsoft.AspNetCore.Mvc;
using SafeVault.Backend.Middleware;
using SafeVault.Backend.Models;
using SafeVault.Backend.Services;

namespace SafeVault.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VaultController : ControllerBase
    {
        private readonly IDbService _db;
        public VaultController(IDbService db) => _db = db;

        [HttpGet]
        public IActionResult GetAll()
        {
            var items = _db.GetAll();
            return Ok(new { data = items, count = items.Count() });
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var item = _db.Get(id);
            if (item == null) return NotFound(new { error = "Not found" });
            // Only return value to owner or admin in a real app. This demo returns it for simplicity.
            return Ok(new { data = item });
        }

        [HttpPost]
        [AuthorizeRole("Admin")]
        public IActionResult Create([FromBody] Secret secret)
        {
            if (!ModelState.IsValid) return BadRequest(new { errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
            var created = _db.Create(secret);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, new { data = created });
        }

        [HttpPut("{id}")]
        [AuthorizeRole("Admin")]
        public IActionResult Update(int id, [FromBody] Secret secret)
        {
            if (!ModelState.IsValid) return BadRequest(new { errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
            var updated = _db.Update(id, secret);
            if (updated == null) return NotFound(new { error = "Not found" });
            return NoContent();
        }

        [HttpDelete("{id}")]
        [AuthorizeRole("Admin")]
        public IActionResult Delete(int id)
        {
            var ok = _db.Delete(id);
            if (!ok) return NotFound(new { error = "Not found" });
            return NoContent();
        }
    }
}
