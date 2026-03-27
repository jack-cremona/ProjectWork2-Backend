using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PW2_Gruppo2.Data;
using PW2_Gruppo2.Dto;

namespace PW2_Gruppo2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly CRM_DbContext _ctx;
        private readonly Mapper _mapper;

        public CompanyController(CRM_DbContext ctx, Mapper mapper)
        {
            _ctx = ctx;
            _mapper = mapper;
        }

        private static string NormalizeVat(string vat) => vat.Trim().ToUpperInvariant();

        private bool VatNumberExists(string vatNumber, int? excludeId = null)
        {
            var normalized = NormalizeVat(vatNumber);

            return _ctx.Companies.Any(c =>
                (excludeId == null || c.Id != excludeId.Value) &&
                c.VatNumber.Trim().ToUpper() == normalized);
        }

        private IQueryable<Company> GetCompaniesWithIncludes()
        {
            return _ctx.Companies
                //Include solo i contatti non eliminati
                .Include(c => c.Contacts!.Where(contact => !contact.IsDeleted))
                .Include(c => c.Address);
        }

        #region CRUD

        // GET: api/company/GetAll
        /// <summary>
        /// Restituisce l'elenco delle aziende con informazioni sintetiche.
        /// </summary>
        /// <returns>Una risposta HTTP 200 con la lista delle aziende.</returns>
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var list = _ctx.Companies
                .Select(co => new CompanyListDto
                {
                    Id = co.Id,
                    Denomination = co.Denomination,
                    Website = co.Website,
                    VatNumber = co.VatNumber,
                    Size = co.Size,
                    Notes = co.Notes,
                    //Conta solo i contatti non eliminati
                    ContactCount = co.Contacts!.Count(c => !c.IsDeleted)
                })
                .ToList();

            return Ok(list);
        }

        // GET: api/company/GetAllWithDetails
        /// <summary>
        /// Restituisce tutte le aziende con i relativi dettagli e relazioni.
        /// </summary>
        /// <returns>Una risposta HTTP 200 con la lista dettagliata delle aziende.</returns>
        [HttpGet("GetAllWithDetails")]
        public IActionResult GetAllWithDetails()
        {
            var companies = GetCompaniesWithIncludes().ToList();
            return Ok(companies.Select(c => _mapper.MapEntityToDto(c)).ToList());
        }

        // GET: api/company/GetSingle/5
        /// <summary>
        /// Restituisce una singola azienda in formato lista tramite ID.
        /// </summary>
        /// <param name="id">Identificatore dell'azienda.</param>
        /// <returns>
        /// Una risposta HTTP 200 con i dati dell'azienda;
        /// HTTP 404 se l'azienda non esiste.
        /// </returns>
        [HttpGet("GetSingle/{id}")]
        public IActionResult GetSingle(int id)
        {
            var company = _ctx.Companies
                .Include(c => c.Contacts!.Where(contact => !contact.IsDeleted))
                .FirstOrDefault(c => c.Id == id);

            if (company == null) return StatusCode(404, "Azienda non trovata");
            return Ok(_mapper.MapEntityToListDto(company));
        }

        // GET: api/company/GetSingleWithDetails/5
        /// <summary>
        /// Restituisce il dettaglio completo di una singola azienda.
        /// </summary>
        /// <param name="id">Identificatore dell'azienda.</param>
        /// <returns>
        /// Una risposta HTTP 200 con i dettagli dell'azienda;
        /// HTTP 404 se non trovata.
        /// </returns>
        [HttpGet("GetSingleWithDetails/{id}")]
        public IActionResult GetSingleWithDetails(int id)
        {
            var company = GetCompaniesWithIncludes().FirstOrDefault(c => c.Id == id);
            if (company == null) return StatusCode(404, "Azienda non trovata.");
            return Ok(_mapper.MapEntityToDto(company));
        }

        // POST: api/company/Create
        /// <summary>
        /// Crea una nuova azienda.
        /// </summary>
        /// <param name="dto">Dati necessari alla creazione dell'azienda.</param>
        /// <returns>
        /// Una risposta HTTP 201 con la risorsa creata;
        /// HTTP 400 in caso di dati non validi o errori di creazione.
        /// </returns>
        [HttpPost("Create")]
        public IActionResult Create(CompanyCreateDto dto)
        {
            if (!dto.IdAddress.HasValue)
                return BadRequest("IdAddress è obbligatorio.");
            if (!_ctx.Addresses.Any(a => a.Id == dto.IdAddress.Value))
                return BadRequest("Address non trovato.");
            if (VatNumberExists(dto.VatNumber))
                return Conflict("Esiste già un'azienda con la stessa Partita IVA.");

            var company = _mapper.MapDtoToEntity(dto);

            try
            {
                _ctx.Companies.Add(company);
                _ctx.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Errore durante la creazione dell'Azienda: {ex.Message}.");
            }

            var created = GetCompaniesWithIncludes().FirstOrDefault(c => c.Id == company.Id);
            return CreatedAtAction(nameof(GetSingleWithDetails), new { id = company.Id }, _mapper.MapEntityToDto(created!));
        }

        /// <summary>
        /// Aggiorna parzialmente i dati di un'azienda esistente.
        /// </summary>
        /// <param name="id">Identificatore dell'azienda da aggiornare.</param>
        /// <param name="dto">Campi da aggiornare.</param>
        /// <returns>
        /// Una risposta HTTP 200 con l'azienda aggiornata;
        /// HTTP 400 per dati non validi;
        /// HTTP 404 se l'azienda non esiste;
        /// HTTP 406 in caso di errore di aggiornamento.
        /// </returns>
        [HttpPatch("Update/{id:int}")]
        public IActionResult Patch(int id, [FromBody] CompanyPatchDto dto)
        {
            var company = _ctx.Companies.FirstOrDefault(c => c.Id == id);
            if (company == null) return StatusCode(404, "Azienda non trovata");

            if (dto.IdAddress.HasValue)
            {
                if (!_ctx.Addresses.Any(a => a.Id == dto.IdAddress.Value)) return BadRequest("Address non trovato.");
                company.IdAddress = dto.IdAddress.Value;
            }

            var targetVatNumber = dto.VatNumber ?? company.VatNumber;
            if (VatNumberExists(targetVatNumber, id))
                return Conflict("Esiste già un'azienda con la stessa Partita IVA.");

            if (dto.Denomination != null) company.Denomination = dto.Denomination;
            if (dto.Website != null) company.Website = dto.Website;
            if (dto.VatNumber != null) company.VatNumber = dto.VatNumber;
            if (dto.Size.HasValue) company.Size = dto.Size.Value;
            if (dto.Notes != null) company.Notes = dto.Notes;

            try
            {
                _ctx.SaveChanges();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return Conflict($"Conflitto durante la modifica dell'Azienda: {ex.Message}.");
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Errore durante la modifica dell'Azienda: {ex.Message}.");
            }

            var updated = GetCompaniesWithIncludes().FirstOrDefault(c => c.Id == id);
            return Ok(_mapper.MapEntityToDto(updated!));
        }

        // DELETE: api/company/Delete/5
        /// <summary>
        /// Elimina un'azienda esistente.
        /// </summary>
        /// <param name="id">Identificatore dell'azienda da eliminare.</param>
        /// <returns>
        /// Una risposta HTTP 204 se l'eliminazione va a buon fine;
        /// HTTP 404 se l'azienda non è stata trovata;
        /// HTTP 409 in caso di errore durante la cancellazione.
        /// </returns>
        [HttpDelete("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            var company = _ctx.Companies.FirstOrDefault(c => c.Id == id);
            if (company == null) return StatusCode(404, "Azienda non trovata.");

            try
            {
                _ctx.Companies.Remove(company);
                _ctx.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(409, $"Errore durante la cancellazione dell'Azienda: {ex.Message}.");
            }
            return NoContent();
        }

        #endregion
    }
}
