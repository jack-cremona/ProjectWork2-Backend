using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PW2_Gruppo2.Data;
using PW2_Gruppo2.Dto;

namespace PW2_Gruppo2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly CRM_DbContext _ctx;
        private readonly Mapper _mapper;

        public ContactController(CRM_DbContext ctx, Mapper mapper)
        {
            _ctx = ctx;
            _mapper = mapper;
        }

        // METODO PRIVATO CON TUTTE LE INCLUDE E FILTRO PER CANCELLAZIONE LOGICA
        private IQueryable<Contact> GetContactsWithIncludes()
        {
            return _ctx.Contacts
                .Where(c => !c.IsDeleted) // Nascondiamo i cancellati logicamente
                .Include(c => c.ContactType)
                .Include(c => c.Company)
                .Include(c => c.Address)
                .Include(c => c.MailAddresses!)
                    .ThenInclude(m => m.Type)
                .Include(c => c.PhoneNumbers!)
                    .ThenInclude(p => p.Type)
                .Include(c => c.Groups!)
                    .ThenInclude(g => g.Category);
        }

        #region CRUD

        // GET: api/contact/GetAll
        /// <summary>
        /// Restituisce l'elenco dei contatti non eliminati logicamente.
        /// </summary>
        /// <returns>Una risposta HTTP 200 con la lista dei contatti.</returns>
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            // Filtriamo anche qui i contatti eliminati logicamente
            var contacts = _ctx.Contacts.Where(c => !c.IsDeleted).ToList();
            return Ok(contacts.Select(c => _mapper.MapEntityToListDto(c)).ToList());
        }

        // GET: api/contact/GetAllWithDetails
        /// <summary>
        /// Restituisce i contatti non eliminati con tutti i dettagli correlati.
        /// </summary>
        /// <returns>Una risposta HTTP 200 con la lista dettagliata dei contatti.</returns>
        [HttpGet("GetAllWithDetails")]
        public IActionResult GetAllWithDetails()
        {
            var contacts = GetContactsWithIncludes().ToList();
            return Ok(contacts.Select(c => _mapper.MapEntityToDto(c)).ToList());
        }

        // GET: api/contact/GetSingle/5
        /// <summary>
        /// Restituisce un singolo contatto non eliminato tramite ID.
        /// </summary>
        /// <param name="id">Identificatore del contatto.</param>
        /// <returns>
        /// Una risposta HTTP 200 con i dati del contatto;
        /// HTTP 404 se il contatto non esiste.
        /// </returns>
        [HttpGet("GetSingle/{id}")]
        public IActionResult GetSingle(int id)
        {
            var contact = _ctx.Contacts.FirstOrDefault(c => c.Id == id && !c.IsDeleted);
            if (contact == null) return StatusCode(404, "Contatto non trovato.");
            return Ok(_mapper.MapEntityToListDto(contact));
        }

        // GET: api/contact/GetSingleWithDetails/5
        /// <summary>
        /// Restituisce il dettaglio completo di un contatto non eliminato.
        /// </summary>
        /// <param name="id">Identificatore del contatto.</param>
        /// <returns>
        /// Una risposta HTTP 200 con il dettaglio del contatto;
        /// HTTP 404 se il contatto non esiste.
        /// </returns>
        [HttpGet("GetSingleWithDetails/{id}")]
        public IActionResult GetSingleWithDetails(int id)
        {
            var contact = GetContactsWithIncludes().FirstOrDefault(c => c.Id == id);
            if (contact == null) return StatusCode(404, "Contatto non trovato.");
            return Ok(_mapper.MapEntityToDto(contact));
        }

        // POST: api/contact/Create
        /// <summary>
        /// Crea un nuovo contatto dopo aver validato le relazioni esterne.
        /// </summary>
        /// <param name="dto">Dati del contatto da creare.</param>
        /// <returns>
        /// Una risposta HTTP 201 con il contatto creato;
        /// HTTP 400 in caso di input non valido o errore in creazione.
        /// </returns>
        [HttpPost("Create")]
        public IActionResult Create(ContactCreateDto dto)
        {
            if (!_ctx.ContactTypes.Any(ct => ct.Id == dto.IdContactType))
                return BadRequest("ContactType non trovato.");
            if (dto.IdCompany.HasValue && !_ctx.Companies.Any(co => co.Id == dto.IdCompany))
                return BadRequest("Company non trovata.");
            if (dto.IdAddress.HasValue && !_ctx.Addresses.Any(a => a.Id == dto.IdAddress))
                return BadRequest("Address non trovato.");

            var contact = _mapper.MapDtoToEntity(dto);
            // Forza IsDeleted a false alla creazione per sicurezza
            contact.IsDeleted = false;

            try
            {
                _ctx.Contacts.Add(contact);
                _ctx.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Errore durante la creazione del Contatto: {ex.Message}");
            }

            var created = GetContactsWithIncludes().FirstOrDefault(c => c.Id == contact.Id);
            return CreatedAtAction(nameof(GetSingleWithDetails), new { id = contact.Id }, _mapper.MapEntityToDto(created!));
        }

        /// <summary>
        /// Aggiorna parzialmente un contatto non eliminato.
        /// </summary>
        /// <param name="id">Identificatore del contatto da aggiornare.</param>
        /// <param name="dto">Campi da modificare.</param>
        /// <returns>
        /// Una risposta HTTP 200 con il contatto aggiornato;
        /// HTTP 400 per dati non validi;
        /// HTTP 404 se il contatto non esiste;
        /// HTTP 406 in caso di errore in aggiornamento.
        /// </returns>
        [HttpPatch("Update/{id:int}")]
        public IActionResult Patch(int id, [FromBody] ContactPatchDto dto)
        {
            var contact = _ctx.Contacts.FirstOrDefault(c => c.Id == id && !c.IsDeleted);
            if (contact == null) return StatusCode(404, "Contatto non trovato.");

            if (dto.IdContactType.HasValue)
            {
                if (!_ctx.ContactTypes.Any(ct => ct.Id == dto.IdContactType.Value)) return BadRequest("ContactType non trovato.");
                contact.IdContactType = dto.IdContactType.Value;
            }
            if (dto.IdCompany.HasValue)
            {
                if (!_ctx.Companies.Any(co => co.Id == dto.IdCompany.Value)) return BadRequest("Company non trovata.");
                contact.IdCompany = dto.IdCompany.Value;
            }
            if (dto.IdAddress.HasValue)
            {
                if (!_ctx.Addresses.Any(a => a.Id == dto.IdAddress.Value)) return BadRequest("Address non trovato.");
                contact.IdAddress = dto.IdAddress.Value;
            }

            if (dto.Name != null) contact.Name = dto.Name;
            if (dto.Surname != null) contact.Surname = dto.Surname;
            if (dto.Title != null) contact.Title = dto.Title;
            if (dto.WorkRole != null) contact.WorkRole = dto.WorkRole;
            if (dto.Gender != null && dto.Gender.Length > 0) contact.Gender = dto.Gender[0];
            if (dto.Birthday.HasValue) contact.Birthday = dto.Birthday.Value;
            if (dto.Notes != null) contact.Notes = dto.Notes;

            try
            {
                _ctx.SaveChanges();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return Conflict($"Conflitto di concorrenza durante la modifica del Contatto: {ex.Message}.");
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Errore durante la modifica del Contatto: {ex.Message}.");
            }

            var updated = GetContactsWithIncludes().FirstOrDefault(c => c.Id == id);
            return Ok(_mapper.MapEntityToDto(updated!));
        }

        // DELETE: api/contact/Delete/5
        /// <summary>
        /// Elimina un contatto applicando cancellazione logica o fisica in base ai gruppi associati.
        /// </summary>
        /// <param name="id">Identificatore del contatto da eliminare.</param>
        /// <returns>
        /// Una risposta HTTP 204 se l'operazione riesce;
        /// HTTP 404 se il contatto non esiste;
        /// HTTP 409 in caso di errore durante la cancellazione.
        /// </returns>
        [HttpDelete("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            // E' FONDAMENTALE includere la lista dei gruppi (Include) per fare il conteggio
            var contact = _ctx.Contacts
                .Include(c => c.Groups)
                .FirstOrDefault(c => c.Id == id && !c.IsDeleted);

            if (contact == null)
                return NotFound();

            // LOGICA RICHIESTA DALLA TRACCIA:
            if (contact.Groups != null && contact.Groups.Any())
            {
                // Se fa parte di uno o più gruppi -> CANCELLAZIONE LOGICA
                contact.IsDeleted = true;
            }
            else
            {
                // Se NON fa parte di nessun gruppo -> CANCELLAZIONE FISICA
                _ctx.Contacts.Remove(contact);
            }

            try
            {
                _ctx.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(409, $"Errore durante la cancellazione del Contatto: {ex.Message}.");
            }
            return NoContent();
        }

        // ===== ENDPOINT SPECIALI =====

        // GET: api/contact/ByCompany/5
        /// <summary>
        /// Restituisce i contatti associati a una specifica azienda.
        /// </summary>
        /// <param name="idCompany">Identificatore dell'azienda.</param>
        /// <returns>
        /// Una risposta HTTP 200 con i contatti dell'azienda;
        /// HTTP 404 se l'azienda non esiste.
        /// </returns>
        [HttpGet("ByCompany/{idCompany}")]
        public IActionResult GetByCompany(int idCompany)
        {
            if (!_ctx.Companies.Any(co => co.Id == idCompany))
                return StatusCode(404, "Company non trovata.");

            var contacts = GetContactsWithIncludes()
                .Where(c => c.IdCompany == idCompany)
                .ToList();

            return Ok(contacts.Select(c => _mapper.MapEntityToDto(c)).ToList());
        }

        // GET: api/contact/ByCategory/5
        /// <summary>
        /// Restituisce i contatti di una categoria raggruppati per azienda.
        /// </summary>
        /// <param name="idCategory">Identificatore della categoria.</param>
        /// <returns>
        /// Una risposta HTTP 200 con i contatti raggruppati;
        /// HTTP 404 se la categoria non esiste.
        /// </returns>
        [HttpGet("ByCategory/{idCategory}")]
        public IActionResult GetByCategory(int idCategory)
        {
            if (!_ctx.Category.Any(c => c.Id == idCategory))
                return StatusCode(404, "Category non trovata.");

            var contacts = GetContactsWithIncludes()
                .Where(c => c.Groups!.Any(g => g.IdCategory == idCategory))
                .ToList();

            var grouped = contacts
                .GroupBy(c => c.Company?.Denomination ?? "Nessuna azienda")
                .Select(g => new
                {
                    Company = g.Key,
                    Contacts = g.Select(c => _mapper.MapEntityToDto(c)).ToList()
                });

            return Ok(grouped);
        }

        #endregion

        //Restore
        //Permette di annullare la cancellazione logica di un contatto, rendendolo nuovamente visibile nelle liste e accessibile tramite i dettagli.
        // PUT: api/contact/Restore/5
        /// <summary>
        /// Ripristina un contatto precedentemente eliminato logicamente.
        /// </summary>
        /// <param name="id">Identificatore del contatto da ripristinare.</param>
        /// <returns>
        /// Una risposta HTTP 200 se il ripristino va a buon fine;
        /// HTTP 404 se il contatto non esiste o non è eliminato logicamente;
        /// HTTP 406 in caso di errore durante il ripristino.
        /// </returns>
        [HttpPut("Restore/{id}")]
        public IActionResult Restore(int id)
        {
            // Cerchiamo specificamente un contatto che è stato eliminato logicamente
            var contact = _ctx.Contacts.FirstOrDefault(c => c.Id == id && c.IsDeleted);

            if (contact == null)
                return StatusCode(404, "Contatto non trovato oppure non è stato eliminato logicamente.");

            // Ripristiniamo il contatto
            contact.IsDeleted = false;

            try
            {
                _ctx.SaveChanges();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return Conflict($"Conflitto di concorrenza durante il ripristino del Contatto: {ex.Message}");
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Errore durante il ripristino del Contatto: {ex.Message}");
            }

            return Ok(new { Message = "Contatto ripristinato con successo" });
        }
    }
}