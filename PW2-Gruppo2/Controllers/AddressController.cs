using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PW2_Gruppo2.Data;
using PW2_Gruppo2.Dto;

namespace PW2_Gruppo2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AddressController : ControllerBase
    {
        private readonly CRM_DbContext _ctx;
        private readonly Mapper _mapper;

        public AddressController(CRM_DbContext ctx, Mapper mapper)
        {
            _ctx = ctx;
            _mapper = mapper;
        }

        private static string Normalize(string value) => value.Trim().ToUpperInvariant();

        private bool AddressExists(string addressName, string city, string postalCode, string country, int? excludeId = null)
        {
            var nAddressName = Normalize(addressName);
            var nCity = Normalize(city);
            var nPostalCode = Normalize(postalCode);
            var nCountry = Normalize(country);

            return _ctx.Addresses.Any(a =>
                (excludeId == null || a.Id != excludeId.Value) &&
                a.AddressName.Trim().ToUpper() == nAddressName &&
                a.City.Trim().ToUpper() == nCity &&
                a.PostalCode.Trim().ToUpper() == nPostalCode &&
                a.Country.Trim().ToUpper() == nCountry);
        }


        //POST: api/AddressController/Create
        /// <summary>
        /// Crea un nuovo record di indirizzo utilizzando i dati dell'indirizzo forniti.
        /// </summary>
        /// <param name="dto">
        /// dati dell'indirizzo da creare. Deve contenere tutti i campi obbligatori e superare la validazione del modello.
        /// </param>
        /// <returns>
        /// Una risposta HTTP 200 con l'identificatore del nuovo indirizzo creato in caso di successo;
        /// altrimenti, una risposta di errore che ne indica il motivo del fallimento.
        /// </returns>
        [HttpPost("Create")]
        public IActionResult Create([FromBody] AddressCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (AddressExists(dto.AddressName, dto.City, dto.PostalCode, dto.Country))
                return Conflict("Esiste già un indirizzo con gli stessi dati.");

            var address = _mapper.MapDtoToEntity(dto);

            try
            {
                _ctx.Addresses.Add(address);
                _ctx.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Errore durante la creazione dell'Indirizzo: {ex.Message}.");
            }

            return Ok(new { address.Id });
        }


        //DELETE: api/AddressController/Delete/5
        /// <summary>
        /// Elimina un indirizzo esistente identificato dal relativo ID.
        /// </summary>
        /// <param name="id">Identificatore dell'indirizzo da eliminare.</param>
        /// <returns>
        /// Una risposta HTTP 204 se l'eliminazione va a buon fine;
        /// HTTP 404 se l'indirizzo non esiste;
        /// HTTP 409 in caso di errore durante la cancellazione.
        /// </returns>
        [HttpDelete("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            var address = _ctx.Addresses.FirstOrDefault(a => a.Id == id);
            if (address == null)
                return StatusCode(404, "Indirizzo non trovato.");
            try
            {
                _ctx.Addresses.Remove(address);
                _ctx.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(409, $"Errore durante la cancellazione dell'Indirizzo: {ex.Message}.");
            }

            return NoContent();
        }


        //GET: api/AddressController/GetAll
        /// <summary>
        /// Restituisce l'elenco completo degli indirizzi presenti nel sistema.
        /// </summary>
        /// <returns>Una risposta HTTP 200 con la lista degli indirizzi.</returns>
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var addresses = _ctx.Addresses.ToList();
            return Ok(addresses);
        }

        /// <summary>
        /// Restituisce il dettaglio di un singolo indirizzo tramite ID.
        /// </summary>
        /// <param name="id">Identificatore dell'indirizzo da recuperare.</param>
        /// <returns>
        /// Una risposta HTTP 200 con il dettaglio dell'indirizzo;
        /// HTTP 404 se l'indirizzo non viene trovato.
        /// </returns>
        [HttpGet("GetSingle/{id}")]
        public IActionResult GetSingle([FromRoute] int id)
        {
            var address = _ctx.Addresses.FirstOrDefault(a => a.Id == id);
            if (address == null)
                return StatusCode(404, "Indirizzo non trovato.");
            return Ok(address);
        }

        /// <summary>
        /// Restituisce tutti gli indirizzi non associati né ad aziende né a contatti.
        /// </summary>
        /// <returns>Una risposta HTTP 200 con la lista degli indirizzi non collegati.</returns>
        [HttpGet("GetUnlinked")]
        public IActionResult GetUnlinked()
        {
            var addresses = _ctx.Addresses
                .Where(a => !_ctx.Companies.Any(c => c.IdAddress == a.Id)
                         && !_ctx.Contacts.Any(ct => ct.IdAddress == a.Id))
                .Select(a => _mapper.MapEntityToDto(a))
                .ToList();

            return Ok(addresses);
        }

        /// <summary>
        /// Aggiorna parzialmente un indirizzo esistente.
        /// </summary>
        /// <param name="id">Identificatore dell'indirizzo da aggiornare.</param>
        /// <param name="newAddress">Dati parziali da applicare all'indirizzo.</param>
        /// <returns>
        /// Una risposta HTTP 204 se l'aggiornamento va a buon fine;
        /// HTTP 400 per input non valido;
        /// HTTP 404 se l'indirizzo non esiste;
        /// HTTP 422 in caso di errore durante il salvataggio.
        /// </returns>
        [HttpPatch("Update/{id}")]
        public IActionResult Update([FromRoute] int id, [FromBody] AddressPatchDto newAddress)
        {
            if (newAddress == null)
                return BadRequest();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (newAddress.AddressName is null &&
                newAddress.City is null &&
                newAddress.PostalCode is null &&
                newAddress.Country is null)
                return BadRequest("Almeno un campo è richiesto.");

            var address = _ctx.Addresses.FirstOrDefault(a => a.Id == id);
            if (address == null)
                return StatusCode(404, "Indirizzo non trovato.");

            var targetAddressName = newAddress.AddressName ?? address.AddressName;
            var targetCity = newAddress.City ?? address.City;
            var targetPostalCode = newAddress.PostalCode ?? address.PostalCode;
            var targetCountry = newAddress.Country ?? address.Country;

            if (AddressExists(targetAddressName, targetCity, targetPostalCode, targetCountry, id))
                return Conflict("Esiste già un indirizzo con gli stessi dati.");

            _mapper.MapDtoToEntity(newAddress, address);

            try
            {
                _ctx.SaveChanges();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return Conflict($"Conflitto durante la modifica dell'Indirizzo: {ex.Message}.");
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Errore durante la modifica dell'Indirizzo: {ex.Message}.");
            }

            return NoContent();
        }
    }
}
