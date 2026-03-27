using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;    
using PW2_Gruppo2.Data;
using PW2_Gruppo2.Dto;

namespace PW2_Gruppo2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MailAddressTypeController : ControllerBase
    {
        private readonly CRM_DbContext _ctx;
        private readonly Mapper _mapper;

        public MailAddressTypeController(CRM_DbContext ctx, Mapper mapper)
        {
            _ctx = ctx;
            _mapper = mapper;
        }

        private static string NormalizeDescription(string description) => description.Trim().ToUpperInvariant();

        private bool DescriptionExists(string description, int? excludeId = null)
        {
            var normalized = NormalizeDescription(description);

            return _ctx.MailAddressesTypes.Any(t =>
                (excludeId == null || t.Id != excludeId.Value) &&
                t.Description.Trim().ToUpper() == normalized);
        }

        /// <summary>
        /// Restituisce tutti i tipi di indirizzo mail.
        /// </summary>
        /// <returns>Una risposta HTTP 200 con la lista dei tipi mail.</returns>
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var types = _ctx.MailAddressesTypes.ToList();
            return Ok(types.Select(t => _mapper.MapEntityToDto(t)).ToList());
        }

        /// <summary>
        /// Restituisce un singolo tipo di indirizzo mail tramite ID.
        /// </summary>
        /// <param name="id">Identificatore del tipo mail.</param>
        /// <returns>
        /// Una risposta HTTP 200 con il tipo richiesto;
        /// HTTP 404 se il tipo non esiste.
        /// </returns>
        [HttpGet("GetSingle/{id}")]
        public IActionResult GetSingle(int id)
        {
            var type = _ctx.MailAddressesTypes.FirstOrDefault(t => t.Id == id);
            if (type == null) return NotFound("Tipo di indirizzo mail non trovato");
            return Ok(_mapper.MapEntityToDto(type));
        }

        /// <summary>
        /// Crea un nuovo tipo di indirizzo mail.
        /// </summary>
        /// <param name="dto">Dati del tipo mail da creare.</param>
        /// <returns>
        /// Una risposta HTTP 201 con il tipo creato;
        /// HTTP 400 in caso di errore durante la creazione.
        /// </returns>
        [HttpPost("Create")]
        public IActionResult Create(MailAddressTypeCreateDto dto)
        {
            if (DescriptionExists(dto.Description))
                return Conflict("Esiste già un tipo mail con la stessa Description.");

            var type = _mapper.MapDtoToEntity(dto);

            try
            {
                _ctx.MailAddressesTypes.Add(type);
                _ctx.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Errore database durante la creazione del Tipo di indirizzo mail: {ex.Message}");
            }

            return CreatedAtAction(nameof(GetSingle), new { id = type.Id }, _mapper.MapEntityToDto(type));
        }

        /// <summary>
        /// Aggiorna un tipo di indirizzo mail esistente.
        /// </summary>
        /// <param name="id">Identificatore del tipo da aggiornare.</param>
        /// <param name="dto">Nuovi dati del tipo mail.</param>
        /// <returns>
        /// Una risposta HTTP 200 con il tipo aggiornato;
        /// HTTP 404 se non trovato;
        /// HTTP 406 in caso di errore durante il salvataggio.
        /// </returns>
        [HttpPut("Update/{id}")]
        public IActionResult Update(int id, MailAddressTypeCreateDto dto)
        {
            var type = _ctx.MailAddressesTypes.FirstOrDefault(t => t.Id == id);
            if (type == null) return NotFound("Tipo di indirizzo mail non trovato.");

            if (DescriptionExists(dto.Description, id))
                return Conflict("Esiste già un tipo mail con la stessa Description.");

            type.Description = dto.Description;

            try
            {
                _ctx.SaveChanges();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return Conflict($"Conflitto di concorrenza durante la modifica del Tipo di indirizzo mail: {ex.Message}");
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Errore database durante la modifica del Tipo di indirizzo mail: {ex.Message}");
            }

            return Ok(_mapper.MapEntityToDto(type));
        }

        /// <summary>
        /// Elimina un tipo di indirizzo mail.
        /// </summary>
        /// <param name="id">Identificatore del tipo da eliminare.</param>
        /// <returns>
        /// Una risposta HTTP 204 se eliminato;
        /// HTTP 404 se non trovato;
        /// HTTP 409 in caso di errore durante la cancellazione.
        /// </returns>
        [HttpDelete("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            var type = _ctx.MailAddressesTypes.FirstOrDefault(t => t.Id == id);
            if (type == null) return NotFound("Tipo di indirizzo mail non trovato.");

            try
            {
                _ctx.MailAddressesTypes.Remove(type);
                _ctx.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                return Conflict($"Errore durante la cancellazione del Tipo di mail: {ex.Message}");
            }

            return NoContent();
        }
    }
}