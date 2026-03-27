using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PW2_Gruppo2.Data;
using PW2_Gruppo2.Dto;

namespace PW2_Gruppo2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PhoneNumberController : ControllerBase
    {
        private readonly CRM_DbContext _ctx;
        private readonly Mapper _mapper;

        public PhoneNumberController(CRM_DbContext ctx, Mapper mapper)
        {
            _ctx = ctx;
            _mapper = mapper;
        }

        private static string NormalizeText(string value) => value.Trim().ToUpperInvariant();

        private bool PhoneNumberExists(int idContact, int idType, string prefix, string number, int? excludeId = null)
        {
            var normalizedPrefix = NormalizeText(prefix);
            var normalizedNumber = NormalizeText(number);

            return _ctx.PhoneNumbers.Any(p =>
                (excludeId == null || p.Id != excludeId.Value) &&
                p.IdContact == idContact &&
                p.IdType == idType &&
                p.Prefix.Trim().ToUpper() == normalizedPrefix &&
                p.Number.Trim().ToUpper() == normalizedNumber);
        }

        private IQueryable<PhoneNumber> GetBaseQuery()
        {
            return _ctx.PhoneNumbers
                .Include(p => p.Type)
                .Include(p => p.Contact)
                .Where(p => p.Contact != null && !p.Contact.IsDeleted); // Nasconde telefoni di contatti eliminati logicamente
        }

        #region CRUD Base

        /// <summary>
        /// Restituisce tutti i numeri di telefono associati a contatti non eliminati.
        /// </summary>
        /// <returns>Una risposta HTTP 200 con la lista dei numeri di telefono.</returns>
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var list = GetBaseQuery().ToList();
            return Ok(list.Select(p => _mapper.MapEntityToListDto(p)).ToList());
        }

        /// <summary>
        /// Restituisce il dettaglio di un numero di telefono tramite ID.
        /// </summary>
        /// <param name="id">Identificatore del numero di telefono.</param>
        /// <returns>
        /// Una risposta HTTP 200 con il numero richiesto;
        /// HTTP 404 se non trovato.
        /// </returns>
        [HttpGet("GetSingle/{id}")]
        public IActionResult GetSingle(int id)
        {
            var phone = GetBaseQuery().FirstOrDefault(p => p.Id == id);
            if (phone == null) return StatusCode(404, "Numero di telefono non trovato.");
            return Ok(_mapper.MapEntityToDto(phone));
        }

        /// <summary>
        /// Crea un nuovo numero di telefono.
        /// </summary>
        /// <param name="dto">Dati del numero di telefono da creare.</param>
        /// <returns>
        /// Una risposta HTTP 201 con il numero creato;
        /// HTTP 400 per relazioni non valide;
        /// HTTP 422 in caso di errore in fase di creazione.
        /// </returns>
        [HttpPost("Create")]
        public IActionResult Create(PhoneNumberCreateDto dto)
        {
            if (!_ctx.Contacts.Any(c => c.Id == dto.IdContact && !c.IsDeleted))
                return BadRequest("Contatto non trovato o eliminato.");

            if (!_ctx.PhoneNumbersTypes.Any(t => t.Id == dto.IdType))
                return BadRequest("Tipo Telefono non trovato.");

            if (PhoneNumberExists(dto.IdContact, dto.IdType, dto.Prefix, dto.Number))
                return Conflict("Esiste già un numero con stessi contatto, tipo, prefisso e numero.");

            var phone = _mapper.MapDtoToEntity(dto);
            

            try
            {
                _ctx.PhoneNumbers.Add(phone);
                _ctx.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Errore durante la creazione del Numero di telefono: {ex.Message}.");
            }
            

            var created = GetBaseQuery().FirstOrDefault(p => p.Id == phone.Id);
            return CreatedAtAction(nameof(GetSingle), new { id = phone.Id }, _mapper.MapEntityToDto(created!));
        }

        /// <summary>
        /// Aggiorna parzialmente un numero di telefono esistente.
        /// </summary>
        /// <param name="id">Identificatore del numero da aggiornare.</param>
        /// <param name="dto">Campi da aggiornare.</param>
        /// <returns>
        /// Una risposta HTTP 200 con il dettaglio aggiornato;
        /// HTTP 404 se non trovato;
        /// HTTP 400 per dati non validi;
        /// HTTP 422 in caso di errore durante il salvataggio.
        /// </returns>
        [HttpPatch("Update/{id:int}")]
        public IActionResult Patch(int id, [FromBody] PhoneNumberPatchDto dto)
        {
            var phone = _ctx.PhoneNumbers
                .Include(p => p.Type)
                .Include(p => p.Contact)
                .Where(p => p.Contact != null && !p.Contact.IsDeleted)
                .FirstOrDefault(p => p.Id == id);

            if (phone == null)
                return NotFound("Telefono non trovato o relativo a un contatto eliminato.");

            var targetIdContact = dto.IdContact ?? phone.IdContact;
            var targetIdType = dto.IdType ?? phone.IdType;
            var targetPrefix = dto.Prefix ?? phone.Prefix;
            var targetNumber = dto.Number ?? phone.Number;

            if (dto.IdContact.HasValue)
            {
                if (!_ctx.Contacts.Any(c => c.Id == dto.IdContact.Value && !c.IsDeleted))
                    return BadRequest("Contatto non trovato o eliminato.");

                phone.IdContact = dto.IdContact.Value;
            }
            if (dto.IdType.HasValue)
            {
                if (!_ctx.PhoneNumbersTypes.Any(t => t.Id == dto.IdType.Value))
                    return BadRequest("Tipo Telefono non trovato.");
                phone.IdType = dto.IdType.Value;
            }

            if (PhoneNumberExists(targetIdContact, targetIdType, targetPrefix, targetNumber, id))
                return Conflict("Esiste già un numero con stessi contatto, tipo, prefisso e numero.");

            if (dto.Number != null) phone.Number = dto.Number;
            if (dto.Prefix != null) phone.Prefix = dto.Prefix;
            if (dto.Nationality != null) phone.Nationality = dto.Nationality;
            if (dto.Priority.HasValue) phone.Priority = dto.Priority.Value;

            try
            {
                _ctx.SaveChanges();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return Conflict($"Conflitto di concorrenza durante la modifica del Numero di telefono: {ex.Message}.");
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Errore durante la modifica del Numero di telefono: {ex.Message}.");
            }
            

            var updated = _ctx.PhoneNumbers
                .Include(p => p.Type)
                .Include(p => p.Contact)
                .Where(p => p.Contact != null && !p.Contact.IsDeleted)
                .FirstOrDefault(p => p.Id == id);

            return Ok(_mapper.MapEntityToDto(updated!));
        }

        /// <summary>
        /// Elimina un numero di telefono esistente.
        /// </summary>
        /// <param name="id">Identificatore del numero da eliminare.</param>
        /// <returns>
        /// Una risposta HTTP 204 se eliminato;
        /// HTTP 404 se non trovato;
        /// HTTP 500 in caso di errore durante l'eliminazione.
        /// </returns>
        [HttpDelete("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            var phone = _ctx.PhoneNumbers.FirstOrDefault(p => p.Id == id);
            if (phone == null) 
                return StatusCode(404, "Numero di telefono non trovato.");
            try
            {
                _ctx.PhoneNumbers.Remove(phone);
                _ctx.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(409, $"Errore durante l'eliminazione del numero di telefono: {ex.Message}");
            }
            
            return NoContent();
        }

        #endregion

        #region ENDPOINT SPECIALI RICHIESTI DALLA TRACCIA

        // Elenco numeri per Category e tipo numero (parametro opzionale)
        /// <summary>
        /// Restituisce i numeri di telefono dei contatti appartenenti a una categoria, con filtro opzionale per tipo.
        /// </summary>
        /// <param name="idCategory">Identificatore della categoria.</param>
        /// <param name="idType">Identificatore opzionale del tipo di numero.</param>
        /// <returns>Una risposta HTTP 200 con i numeri trovati.</returns>
        [HttpGet("ByCategory/{idCategory}")]
        public IActionResult GetByCategory(int idCategory, [FromQuery] int? idType = null)
        {
            var query = _ctx.PhoneNumbers
                .Include(p => p.Type)
                .Include(p => p.Contact)
                .ThenInclude(c => c!.Groups)
                .Where(p => p.Contact != null && !p.Contact.IsDeleted)
                .Where(p => p.Contact!.Groups!.Any(g => g.IdCategory == idCategory));

            if (idType.HasValue)
                query = query.Where(p => p.IdType == idType.Value);

            var result = query.ToList();
            return Ok(result.Select(p => _mapper.MapEntityToDto(p)).ToList());
        }

        // Elenco numeri per Company e tipo numero (parametro opzionale)
        /// <summary>
        /// Restituisce i numeri di telefono dei contatti di un'azienda, con filtro opzionale per tipo.
        /// </summary>
        /// <param name="idCompany">Identificatore dell'azienda.</param>
        /// <param name="idType">Identificatore opzionale del tipo di numero.</param>
        /// <returns>Una risposta HTTP 200 con i numeri trovati.</returns>
        [HttpGet("ByCompany/{idCompany}")]
        public IActionResult GetByCompany(int idCompany, [FromQuery] int? idType = null)
        {
            var query = GetBaseQuery()
                .Where(p => p.Contact!.IdCompany == idCompany);

            if (idType.HasValue)
                query = query.Where(p => p.IdType == idType.Value);

            var result = query.ToList();
            return Ok(result.Select(p => _mapper.MapEntityToDto(p)).ToList());
        }

        // Elenco numeri per Tipo specifico
        /// <summary>
        /// Restituisce i numeri di telefono associati a un tipo specifico.
        /// </summary>
        /// <param name="idType">Identificatore del tipo numero.</param>
        /// <returns>Una risposta HTTP 200 con i numeri trovati.</returns>
        [HttpGet("ByType/{idType}")]
        public IActionResult GetByType(int idType)
        {
            var result = GetBaseQuery()
                .Where(p => p.IdType == idType)
                .ToList();

            return Ok(result.Select(p => _mapper.MapEntityToDto(p)).ToList());
        }

        #endregion
    }
}