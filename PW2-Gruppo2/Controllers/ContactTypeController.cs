using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PW2_Gruppo2.Data;
using PW2_Gruppo2.Dto;

namespace PW2_Gruppo2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactTypeController : ControllerBase
    {
        private readonly CRM_DbContext _ctx;
        private readonly Mapper _mapper;

        public ContactTypeController(CRM_DbContext ctx, Mapper mapper)
        {
            _ctx = ctx;
            _mapper = mapper;
        }

        private static string NormalizeDescription(string description) => description.Trim().ToUpperInvariant();

        private bool DescriptionExists(string description, int? excludeId = null)
        {
            var normalized = NormalizeDescription(description);

            return _ctx.ContactTypes.Any(t =>
                (excludeId == null || t.Id != excludeId.Value) &&
                t.Description.Trim().ToUpper() == normalized);
        }

        /// <summary>
        /// Restituisce l'elenco completo dei tipi di contatto.
        /// </summary>
        /// <returns>Una risposta HTTP 200 con i tipi di contatto.</returns>
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var types = _ctx.ContactTypes.ToList();
            return Ok(types.Select(t => _mapper.MapEntityToDto(t)).ToList());
        }

        /// <summary>
        /// Restituisce un singolo tipo di contatto tramite ID.
        /// </summary>
        /// <param name="id">Identificatore del tipo di contatto.</param>
        /// <returns>
        /// Una risposta HTTP 200 con il tipo richiesto;
        /// HTTP 404 se non trovato.
        /// </returns>
        [HttpGet("GetSingle/{id}")]
        public IActionResult GetSingle(int id)
        {
            var type = _ctx.ContactTypes.FirstOrDefault(t => t.Id == id);
            if (type == null) return StatusCode(404, "Tipo di Contatto non trovato.");
            return Ok(_mapper.MapEntityToDto(type));
        }

        /// <summary>
        /// Crea un nuovo tipo di contatto.
        /// </summary>
        /// <param name="dto">Dati del tipo di contatto da creare.</param>
        /// <returns>
        /// Una risposta HTTP 201 con la risorsa creata;
        /// HTTP 400 in caso di errore durante la creazione.
        /// </returns>
        [HttpPost("Create")]
        public IActionResult Create(ContactTypeCreateDto dto)
        {
            if (DescriptionExists(dto.Description))
                return Conflict("Esiste già un tipo contatto con la stessa Description.");

            var type = _mapper.MapDtoToEntity(dto);

            try
            {
                _ctx.ContactTypes.Add(type);
                _ctx.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Errore durante la creazione del Tipo di Contatto: {ex.Message}");
            }

            return CreatedAtAction(nameof(GetSingle), new { id = type.Id }, _mapper.MapEntityToDto(type));
        }

        /// <summary>
        /// Aggiorna un tipo di contatto esistente.
        /// </summary>
        /// <param name="id">Identificatore del tipo da aggiornare.</param>
        /// <param name="dto">Nuovi dati del tipo di contatto.</param>
        /// <returns>
        /// Una risposta HTTP 200 con il tipo aggiornato;
        /// HTTP 404 se non trovato;
        /// HTTP 406 in caso di errore durante il salvataggio.
        /// </returns>
        [HttpPut("Update/{id}")]
        public IActionResult Update(int id, ContactTypeCreateDto dto)
        {
            var type = _ctx.ContactTypes.FirstOrDefault(t => t.Id == id);
            if (type == null) return StatusCode(404, "Tipo di Contatto non trovato.");

            if (DescriptionExists(dto.Description, id))
                return Conflict("Esiste già un tipo contatto con la stessa Description.");

            type.Description = dto.Description;

            try
            {
                _ctx.SaveChanges();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return Conflict($"Conflitto durante la modifica del Tipo di Contatto: {ex.Message}.");
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Errore durante la modifica del Tipo di Contatto: {ex.Message}.");
            }

            return Ok(_mapper.MapEntityToDto(type));
        }

        /// <summary>
        /// Elimina un tipo di contatto esistente.
        /// </summary>
        /// <param name="id">Identificatore del tipo da eliminare.</param>
        /// <returns>
        /// Una risposta HTTP 204 se eliminato;
        /// HTTP 404 se non trovato;
        /// HTTP 409 in caso di errore durante l'eliminazione.
        /// </returns>
        [HttpDelete("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            var type = _ctx.ContactTypes.FirstOrDefault(t => t.Id == id);
            if (type == null) return NotFound();

            try
            {
                _ctx.ContactTypes.Remove(type);
                _ctx.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(409, $"Errore durante la cancellazione del Tipo di Contatto: {ex.Message}");
            }

            return NoContent();
        }
    }
}