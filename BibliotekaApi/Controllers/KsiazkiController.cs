using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotekaApi.Data;
using BibliotekaApi.Models;
using BibliotekaApi.DTOs;

namespace BibliotekaApi.Controllers
{
    [Route("books")]
    [ApiController]
    public class KsiazkiController : ControllerBase
    {
        private readonly BibliotekaContext _context;

        public KsiazkiController(BibliotekaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<KsiazkaDto>>> Get([FromQuery] int? authorId)
        {
            var query = _context.Ksiazki.Include(k => k.Autor).AsQueryable();

            if (authorId.HasValue)
            {
                query = query.Where(k => k.AutorId == authorId.Value);
            }

            var ksiazki = await query.ToListAsync();
            var dtos = ksiazki.Select(k => new KsiazkaDto
            {
                Id = k.Id,
                Title = k.Tytul,
                Year = k.RokWydania,
                Author = new AutorDto { Id = k.Autor.Id, FirstName = k.Autor.Imie, LastName = k.Autor.Nazwisko }
            });

            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<KsiazkaDto>> Get(long id)
        {
            if (id > int.MaxValue || id < int.MinValue) return NotFound();
            var k = await _context.Ksiazki.Include(x => x.Autor).FirstOrDefaultAsync(x => x.Id == (int)id);
            if (k == null) return NotFound();

            return Ok(new KsiazkaDto
            {
                Id = k.Id,
                Title = k.Tytul,
                Year = k.RokWydania,
                Author = new AutorDto { Id = k.Autor.Id, FirstName = k.Autor.Imie, LastName = k.Autor.Nazwisko }
            });
        }

        [HttpPost]
        public async Task<ActionResult<KsiazkaDto>> Post(UtworzKsiazkaDto dto)
        {
            var autor = await _context.Autorzy.FindAsync(dto.AuthorId);
            if (autor == null) return BadRequest("Autor nie istnieje");

            var ksiazka = new Ksiazka
            {
                Tytul = dto.Title,
                RokWydania = dto.Year,
                AutorId = dto.AuthorId
            };

            _context.Ksiazki.Add(ksiazka);
            await _context.SaveChangesAsync();

            var resultDto = new KsiazkaDto
            {
                Id = ksiazka.Id,
                Title = ksiazka.Tytul,
                Year = ksiazka.RokWydania,
                Author = new AutorDto { Id = autor.Id, FirstName = autor.Imie, LastName = autor.Nazwisko }
            };

            return CreatedAtAction(nameof(Get), new { id = ksiazka.Id }, resultDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(long id, UtworzKsiazkaDto dto)
        {
            if (id > int.MaxValue || id < int.MinValue) return NotFound();
            var ksiazka = await _context.Ksiazki.FindAsync((int)id);
            if (ksiazka == null) return NotFound();

            var autorIstnieje = await _context.Autorzy.AnyAsync(a => a.Id == dto.AuthorId);
            if (!autorIstnieje) return BadRequest("Autor nie istnieje");

            ksiazka.Tytul = dto.Title;
            ksiazka.RokWydania = dto.Year;
            ksiazka.AutorId = dto.AuthorId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            if (id > int.MaxValue || id < int.MinValue) return NotFound();
            var ksiazka = await _context.Ksiazki.FindAsync((int)id);
            if (ksiazka == null) return NotFound();

            _context.Ksiazki.Remove(ksiazka);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}