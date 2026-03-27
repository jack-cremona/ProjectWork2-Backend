using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PW2_Gruppo2.Data;
using PW2_Gruppo2.Dto;

namespace PW2_Gruppo2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PhoneNumberTypeController : ControllerBase
    {
        private readonly CRM_DbContext _ctx;
        private readonly Mapper _mapper;

        public PhoneNumberTypeController(CRM_DbContext ctx, Mapper mapper)
        {
            _ctx = ctx;
            _mapper = mapper;
        }

        private static string NormalizeDescription(string description) => description.Trim().ToUpperInvariant();

        private bool DescriptionExists(string description, int? excludeId = null)
        {
            var normalized = NormalizeDescription(description);

            return _ctx.PhoneNumbersTypes.Any(t =>
                (excludeId == null || t.Id != excludeId.Value) &&
                t.Description.Trim().ToUpper() == normalized);
        }

        /// <summary>
        /// Restituisce tutti i tipi di numero di telefono.
        /// </summary>
        /// <returns>Una risposta HTTP 200 con la lista dei tipi telefono.</returns>
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var types = _ctx.PhoneNumbersTypes.ToList();
            return Ok(types.Select(t => _mapper.MapEntityToDto(t)).ToList());
        }

        /// <summary>
        /// Restituisce un singolo tipo di numero di telefono tramite ID.
        /// </summary>
        /// <param name="id">Identificatore del tipo telefono.</param>
        /// <returns>
        /// Una risposta HTTP 200 con il tipo richiesto;
        /// HTTP 404 se non trovato.
        /// </returns>
        [HttpGet("GetSingle/{id}")]
        public IActionResult GetSingle(int id)
        {
            var type = _ctx.PhoneNumbersTypes.FirstOrDefault(t => t.Id == id);
            if (type == null)
                return NotFound("Tipo telefono non trovato.");

            return Ok(_mapper.MapEntityToDto(type));
        }

        /// <summary>
        /// Crea un nuovo tipo di numero di telefono.
        /// </summary>
        /// <param name="dto">Dati del tipo da creare.</param>
        /// <returns>
        /// Una risposta HTTP 201 con il tipo creato;
        /// HTTP 409 se Description già esistente;
        /// HTTP 500 in caso di errore in creazione.
        /// </returns>
        [HttpPost("Create")]
        public IActionResult Create(PhoneNumberTypeCreateDto dto)
        {
            if (DescriptionExists(dto.Description))
                return Conflict("Esiste già un tipo telefono con la stessa Description.");

            var type = _mapper.MapDtoToEntity(dto);

            try
            {
                _ctx.PhoneNumbersTypes.Add(type);
                _ctx.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Errore database durante la creazione del Tipo di numero di telefono: {ex.Message}");
            }

            return CreatedAtAction(nameof(GetSingle), new { id = type.Id }, _mapper.MapEntityToDto(type));
        }

        /// <summary>
        /// Aggiorna un tipo di numero di telefono esistente.
        /// </summary>
        /// <param name="id">Identificatore del tipo da aggiornare.</param>
        /// <param name="dto">Nuovi dati del tipo.</param>
        /// <returns>
        /// Una risposta HTTP 200 con il tipo aggiornato;
        /// HTTP 404 se non trovato;
        /// HTTP 409 se Description già esistente;
        /// HTTP 500 in caso di errore durante l'aggiornamento.
        /// </returns>
        [HttpPut("Update/{id}")]
        public IActionResult Update(int id, PhoneNumberTypeCreateDto dto)
        {
            var type = _ctx.PhoneNumbersTypes.FirstOrDefault(t => t.Id == id);
            if (type == null)
                return NotFound("Tipo telefono non trovato.");

            if (DescriptionExists(dto.Description, id))
                return Conflict("Esiste già un tipo telefono con la stessa Description.");

            type.Description = dto.Description;

            try
            {
                _ctx.SaveChanges();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return Conflict($"Conflitto di concorrenza durante la modifica del Tipo di numero di telefono: {ex.Message}");
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Errore database durante la modifica del Tipo di numero di telefono: {ex.Message}");
            }

            return Ok(_mapper.MapEntityToDto(type));
        }

        /// <summary>
        /// Elimina un tipo di numero di telefono.
        /// </summary>
        /// <param name="id">Identificatore del tipo da eliminare.</param>
        /// <returns>
        /// Una risposta HTTP 204 se eliminato;
        /// HTTP 404 se non trovato;
        /// HTTP 409 in caso di vincoli relazionali;
        /// HTTP 500 in caso di altri errori DB.
        /// </returns>
        [HttpDelete("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            var type = _ctx.PhoneNumbersTypes.FirstOrDefault(t => t.Id == id);
            if (type == null)
                return NotFound("Tipo telefono non trovato.");

            try
            {
                _ctx.PhoneNumbersTypes.Remove(type);
                _ctx.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                return Conflict($"Impossibile cancellare il Tipo di numero di telefono: è probabilmente referenziato da altri record. Dettaglio: {ex.Message}");
            }

            return NoContent();
        }
    }
}