using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASP260325.Data;
using ASP260325.Models;

namespace ASP260325.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class AllatoksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AllatoksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Allatoks
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Allatok>>> GetAllatoks()
        {
            return await _context.Allatoks.ToListAsync();
        }

        // GET: api/Allatoks/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Allatok>> GetAllatok(int id)
        {
            var allatok = await _context.Allatoks.FindAsync(id);

            if (allatok == null)
            {
                return NotFound();
            }

            return allatok;
        }

        // PUT: api/Allatoks/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAllatok(int id, Allatok allatok)
        {
            if (id != allatok.AllatId)
            {
                return BadRequest();
            }

            _context.Entry(allatok).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AllatokExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Allatoks
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Allatok>> PostAllatok(Allatok allatok)
        {
            _context.Allatoks.Add(allatok);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetAllatok", new { id = allatok.AllatId }, allatok);
        }

        // DELETE: api/Allatoks/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAllatok(int id)
        {
            var allatok = await _context.Allatoks.FindAsync(id);
            if (allatok == null)
            {
                return NotFound();
            }

            _context.Allatoks.Remove(allatok);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AllatokExists(int id)
        {
            return _context.Allatoks.Any(e => e.AllatId == id);
        }
    }
}
