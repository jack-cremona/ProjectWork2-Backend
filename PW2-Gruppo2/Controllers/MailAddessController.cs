using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PW2_Gruppo2.Data;
using PW2_Gruppo2.Dto;

namespace PW2_Gruppo2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MailAddressController : ControllerBase
    {
        private readonly CRM_DbContext _ctx;
        private readonly Mapper _mapper;

        public MailAddressController(CRM_DbContext ctx, Mapper mapper)
        {
            _ctx = ctx;
            _mapper = mapper;
        }

        private static string NormalizeMail(string mail) => mail.Trim().ToUpperInvariant();

        private bool MailExists(int idContact, string mail, int? excludeId = null)
        {
            var normalizedMail = NormalizeMail(mail);

            return _ctx.MailAddresses.Any(m =>
                (excludeId == null || m.Id != excludeId.Value) &&
                m.IdContact == idContact &&
                m.Mail.Trim().ToUpper() == normalizedMail);
        }

        #region CRUD Base

        [HttpGet("GetAll")]
        /// <summary>
        /// Restituisce tutti gli indirizzi mail associati a contatti non eliminati.
        /// </summary>
        /// <returns>Una risposta HTTP 200 con la lista degli indirizzi mail.</returns>
        public IActionResult GetAll()
        {
            var list = _ctx.MailAddresses
                .Include(m => m.Type)
                .Include(m => m.Contact)
                .Where(m => m.Contact != null && !m.Contact.IsDeleted)
                .ToList();

            return Ok(list.Select(m => _mapper.MapEntityToListDto(m)).ToList());
        }

        /// <summary>
        /// Restituisce il dettaglio di un indirizzo mail tramite ID.
        /// </summary>
        /// <param name="id">Identificatore dell'indirizzo mail.</param>
        /// <returns>
        /// Una risposta HTTP 200 con il dettaglio richiesto;
        /// HTTP 404 se l'indirizzo non esiste.
        /// </returns>
        [HttpGet("GetSingle/{id:int}")]
        public IActionResult GetSingle(int id)
        {
            var mail = _ctx.MailAddresses
                .Include(m => m.Type)
                .Include(m => m.Contact)
                .Where(m => m.Contact != null && !m.Contact.IsDeleted)
                .FirstOrDefault(m => m.Id == id);

            if (mail == null) return StatusCode(404, "Indirizzo mail non trovato.");

            return Ok(_mapper.MapEntityToDto(mail));
        }

        /// <summary>
        /// Crea un nuovo indirizzo mail collegato a un contatto.
        /// </summary>
        /// <param name="dto">Dati dell'indirizzo mail da creare.</param>
        /// <returns>
        /// Una risposta HTTP 201 con la risorsa creata;
        /// HTTP 400 in caso di validazione non superata o errore di creazione.
        /// </returns>
        [HttpPost("Create")]
        public IActionResult Create([FromBody] MailAddressCreateDto dto)
        {
            // Validazione Foreign Keys
            if (!_ctx.Contacts.Any(c => c.Id == dto.IdContact && !c.IsDeleted))
                return BadRequest("Contatto non trovato o eliminato.");

            if (!_ctx.MailAddressesTypes.Any(t => t.Id == dto.IdType))
                return BadRequest("Tipo Mail non trovato.");

            if (MailExists(dto.IdContact, dto.Mail))
                return Conflict("Esiste già la stessa mail per questo contatto.");

            var mail = _mapper.MapDtoToEntity(dto);

            try
            {
                _ctx.MailAddresses.Add(mail);
                _ctx.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, ex.Message);
            }

            var created = _ctx.MailAddresses
                .Include(m => m.Type)
                .Include(m => m.Contact)
                .Where(m => m.Contact != null && !m.Contact.IsDeleted)
                .FirstOrDefault(m => m.Id == mail.Id);

            return CreatedAtAction(nameof(GetSingle), new { id = mail.Id }, _mapper.MapEntityToDto(created!));
        }

        /// <summary>
        /// Aggiorna parzialmente un indirizzo mail esistente.
        /// </summary>
        /// <param name="id">Identificatore dell'indirizzo mail da aggiornare.</param>
        /// <param name="dto">Campi da aggiornare.</param>
        /// <returns>
        /// Una risposta HTTP 200 con il dettaglio aggiornato;
        /// HTTP 404 se non trovato;
        /// HTTP 400 per dati non validi;
        /// HTTP 406 in caso di errore durante il salvataggio.
        /// </returns>
        [HttpPatch("Update/{id:int}")]
        public IActionResult Patch(int id, [FromBody] MailAddressPatchDto dto)
        {
            var mail = _ctx.MailAddresses
                .Include(m => m.Type)
                .Include(m => m.Contact)
                .Where(m => m.Contact != null && !m.Contact.IsDeleted)
                .FirstOrDefault(m => m.Id == id);

            if (mail == null) return StatusCode(404, "Indirizzo non trovato o relativo a un contatto eliminato.");

            var targetIdContact = dto.IdContact ?? mail.IdContact;
            var targetMail = dto.Mail ?? mail.Mail;

            if (dto.IdContact.HasValue)
            {
                if (!_ctx.Contacts.Any(c => c.Id == dto.IdContact.Value && !c.IsDeleted)) return BadRequest("Contatto non trovato o eliminato.");
                mail.IdContact = dto.IdContact.Value;
            }
            if (dto.IdType.HasValue)
            {
                if (!_ctx.MailAddressesTypes.Any(t => t.Id == dto.IdType.Value)) return BadRequest("Tipo Mail non trovato.");
                mail.IdType = dto.IdType.Value;
            }

            if (MailExists(targetIdContact, targetMail, id))
                return Conflict("Esiste già la stessa mail per questo contatto.");

            if (dto.Mail != null) mail.Mail = dto.Mail;
            if (dto.Priority.HasValue) mail.Priority = dto.Priority.Value;

            try
            {
                _ctx.SaveChanges();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return Conflict(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, ex.Message);
            }

            var updated = _ctx.MailAddresses
                .Include(m => m.Type)
                .Include(m => m.Contact)
                .Where(m => m.Contact != null && !m.Contact.IsDeleted)
                .FirstOrDefault(m => m.Id == id);

            return Ok(_mapper.MapEntityToDto(updated!));
        }

        /// <summary>
        /// Elimina un indirizzo mail esistente.
        /// </summary>
        /// <param name="id">Identificatore dell'indirizzo mail da eliminare.</param>
        /// <returns>
        /// Una risposta HTTP 204 se eliminato;
        /// HTTP 404 se non trovato;
        /// HTTP 409 in caso di errore durante l'eliminazione.
        /// </returns>
        [HttpDelete("Delete/{id:int}")]
        public IActionResult Delete(int id)
        {
            var mail = _ctx.MailAddresses.FirstOrDefault(m => m.Id == id);

            if (mail == null)
                return StatusCode(404, "Indirizzo mail non trovato.");

            try
            {
                _ctx.MailAddresses.Remove(mail);
                _ctx.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(409, $"Errore durante l'eliminazione: {ex.Message}");
            }

            return NoContent();
        }

        #endregion

        #region ENDPOINT SPECIALI RICHIESTI DALLA TRACCIA

        // Elenco mail per Category e tipo mail (parametro opzionale)
        /// <summary>
        /// Restituisce gli indirizzi mail dei contatti di una categoria, filtrabili per tipo.
        /// </summary>
        /// <param name="idCategory">Identificatore della categoria.</param>
        /// <param name="idType">Identificatore opzionale del tipo mail.</param>
        /// <returns>Una risposta HTTP 200 con la lista degli indirizzi mail filtrati.</returns>
        [HttpGet("ByCategory/{idCategory:int}")]
        public IActionResult GetByCategory(int idCategory, [FromQuery] int? idType = null)
        {
            var query = _ctx.MailAddresses
                .Include(m => m.Type)
                .Include(m => m.Contact)
                .ThenInclude(c => c!.Groups)
                .Where(m => m.Contact != null && !m.Contact.IsDeleted)
                .Where(m => m.Contact!.Groups!.Any(g => g.IdCategory == idCategory));

            if (idType.HasValue)
                query = query.Where(m => m.IdType == idType.Value);

            var result = query.ToList();
            return Ok(result.Select(m => _mapper.MapEntityToDto(m)).ToList());
        }

        // Elenco mail per Company e tipo mail (parametro opzionale)
        /// <summary>
        /// Restituisce gli indirizzi mail dei contatti di un'azienda, filtrabili per tipo.
        /// </summary>
        /// <param name="idCompany">Identificatore dell'azienda.</param>
        /// <param name="idType">Identificatore opzionale del tipo mail.</param>
        /// <returns>Una risposta HTTP 200 con la lista degli indirizzi mail filtrati.</returns>
        [HttpGet("ByCompany/{idCompany:int}")]
        public IActionResult GetByCompany(int idCompany, [FromQuery] int? idType = null)
        {
            var query = _ctx.MailAddresses
                .Include(m => m.Type)
                .Include(m => m.Contact)
                .Where(m => m.Contact != null && !m.Contact.IsDeleted)
                .Where(m => m.Contact!.IdCompany == idCompany);

            if (idType.HasValue)
                query = query.Where(m => m.IdType == idType.Value);

            var result = query.ToList();
            return Ok(result.Select(m => _mapper.MapEntityToDto(m)).ToList());
        }

        // Elenco mail per Tipo specifico
        /// <summary>
        /// Restituisce gli indirizzi mail associati a uno specifico tipo.
        /// </summary>
        /// <param name="idType">Identificatore del tipo mail.</param>
        /// <returns>Una risposta HTTP 200 con la lista degli indirizzi mail trovati.</returns>
        [HttpGet("ByType/{idType:int}")]
        public IActionResult GetByType(int idType)
        {
            var result = _ctx.MailAddresses
                .Include(m => m.Type)
                .Include(m => m.Contact)
                .Where(m => m.Contact != null && !m.Contact.IsDeleted)
                .Where(m => m.IdType == idType)
                .ToList();

            return Ok(result.Select(m => _mapper.MapEntityToDto(m)).ToList());
        }

        #endregion
    }
}