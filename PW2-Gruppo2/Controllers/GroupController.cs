using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PW2_Gruppo2.Data;

namespace PW2_Gruppo2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GroupController : ControllerBase
    {
        private readonly CRM_DbContext _ctx;

        public GroupController(CRM_DbContext ctx)
        {
            _ctx = ctx;
        }

        /// <summary>
        /// Associa una categoria a un contatto creando un record di gruppo.
        /// </summary>
        /// <param name="contactId">Identificatore del contatto.</param>
        /// <param name="categoryId">Identificatore della categoria.</param>
        /// <returns>
        /// Una risposta HTTP 200 in caso di associazione riuscita;
        /// HTTP 404 se contatto o categoria non esistono;
        /// HTTP 400 se l'associazione è duplicata o fallisce la creazione.
        /// </returns>
        [HttpPost("AddCategoryToContact")]
        public IActionResult AddCategoryToContact([FromQuery] int contactId, [FromQuery] int categoryId)
        {
            if (!_ctx.Contacts.Any(c => c.Id == contactId))
                return StatusCode(404, $"Contatto con ID {contactId} non trovato.");

            if (!_ctx.Category.Any(c => c.Id == categoryId))
                return StatusCode(404, $"Categoria con ID {categoryId} non trovata.");

            //Controllo duplicati
            if (_ctx.Groups.Any(g => g.IdContact == contactId && g.IdCategory == categoryId))
                return BadRequest($"Contatto con ID {contactId} è già nella categoria con ID {categoryId}.");

            var group = new Group
            {
                IdContact = contactId,
                IdCategory = categoryId
            };

            try
            {
                _ctx.Groups.Add(group);
                _ctx.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(409, $"Errore nella creazione del Gruppo: {ex.Message}");
            }

            return Ok(new { Message = $"Contatto con ID {contactId} aggiunto alla categoria con ID {categoryId}." });
        }

        /// <summary>
        /// Rimuove l'associazione tra un contatto e una categoria.
        /// </summary>
        /// <param name="contactId">Identificatore del contatto.</param>
        /// <param name="categoryId">Identificatore della categoria.</param>
        /// <returns>
        /// Una risposta HTTP 204 se la rimozione va a buon fine;
        /// HTTP 404 se l'associazione non esiste;
        /// HTTP 409 in caso di errore durante la cancellazione.
        /// </returns>
        [HttpDelete("RemoveCategoryFromContact")]
        public IActionResult RemoveCategoryFromContact([FromQuery] int contactId, [FromQuery] int categoryId)
        {
            var group = _ctx.Groups.FirstOrDefault(g => g.IdContact == contactId && g.IdCategory == categoryId);
            if (group == null)
                return StatusCode(404, "Il contatto non è in questa categoria.");

            try
            {
                _ctx.Groups.Remove(group);
                _ctx.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(409, $"Errore durante la cancellazione del Gruppo: {ex.Message}");
            }

            return NoContent();
        }
    }
}