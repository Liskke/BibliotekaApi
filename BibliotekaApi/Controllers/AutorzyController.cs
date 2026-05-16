using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotekaApi.Data;
using BibliotekaApi.Models;
using BibliotekaApi.DTOs;

namespace BibliotekaApi.Controllers
{
    [Route("authors")]
    [ApiController]
    public class AutorzyController : ControllerBase
    {
        private readonly BibliotekaContext _context;

        public AutorzyController(BibliotekaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AutorDto>>> Get()
        {
            var autorzy = await _context.Autorzy.ToListAsync();
            var dtos = autorzy.Select(a => new AutorDto
            {
                Id = a.Id,
                FirstName = a.Imie,
                LastName = a.Nazwisko
            });
            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AutorDto>> Get(long id)
        {
            if (id > int.MaxValue || id < int.MinValue) return NotFound();
            var author = await _context.Autorzy.FindAsync((int)id);
            if (author == null) return NotFound();

            return Ok(new AutorDto { Id = author.Id, FirstName = author.Imie, LastName = author.Nazwisko });
        }

        [HttpPost]
        public async Task<ActionResult<AutorDto>> Post(UtworzAutorDto dto)
        {
            var autor = new Autor { Imie = dto.FirstName, Nazwisko = dto.LastName };
            _context.Autorzy.Add(autor);
            await _context.SaveChangesAsync();

            var resultDto = new AutorDto { Id = autor.Id, FirstName = autor.Imie, LastName = autor.Nazwisko };
            return CreatedAtAction(nameof(Get), new { id = autor.Id }, resultDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(long id, UtworzAutorDto dto)
        {
            if (id > int.MaxValue || id < int.MinValue) return NotFound();
            var author = await _context.Autorzy.FindAsync((int)id);
            if (author == null) return NotFound();

            author.Imie = dto.FirstName;
            author.Nazwisko = dto.LastName;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            if (id > int.MaxValue || id < int.MinValue) return NotFound();
            var author = await _context.Autorzy.FindAsync((int)id);
            if (author == null) return NotFound();

            _context.Autorzy.Remove(author);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}