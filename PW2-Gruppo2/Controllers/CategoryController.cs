using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PW2_Gruppo2.Data;
using PW2_Gruppo2.Dto;

namespace PW2_Gruppo2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly CRM_DbContext _ctx;
        private readonly Mapper _mapper;

        public CategoryController(CRM_DbContext ctx, Mapper mapper)
        {
            _ctx = ctx;
            _mapper = mapper;
        }

        private static string NormalizeDescription(string description) => description.Trim().ToUpperInvariant();

        private bool DescriptionExists(string description, int? excludeId = null)
        {
            var normalized = NormalizeDescription(description);

            return _ctx.Category.Any(c =>
                (excludeId == null || c.Id != excludeId.Value) &&
                c.Description.Trim().ToUpper() == normalized);
        }



        #region CRUD
        //GET: api/category/GetAll
        /// <summary>
        /// Restituisce l'elenco completo delle categorie.
        /// </summary>
        /// <returns>Una risposta HTTP 200 con tutte le categorie.</returns>
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var categories = _ctx.Category.ToList();
            return Ok(categories);
        }

        //GET: api/category/GetAllWithDetails
        /// <summary>
        /// Restituisce tutte le categorie con il dettaglio dei contatti associati.
        /// </summary>
        /// <returns>Una risposta HTTP 200 con categorie e relativi contatti.</returns>
        [HttpGet("GetAllWithDetails")]
        public IActionResult GetAllWithDetails()
        {
            var categories = _ctx.Category
                .Include(c => c.Groups)
                    .ThenInclude(g => g.Contact)
                .ToList();

            var result = categories.Select(c => new
            {
                CategoryId = c.Id,
                CategoryName = c.Description,
                Contacts = c.Groups
                    .Where(g => g.Contact != null)
                    .Select(g => new
                    {
                        g.Contact.Id,
                        g.Contact.Name,
                        g.Contact.Surname
                    })
                    .ToList()
            }).ToList();

            return Ok(result);
        }


        //GET: api/category/GetSingle/1
        /// <summary>
        /// Restituisce una singola categoria identificata da ID.
        /// </summary>
        /// <param name="id">Identificatore della categoria da recuperare.</param>
        /// <returns>
        /// Una risposta HTTP 200 con la categoria richiesta;
        /// HTTP 404 se la categoria non esiste.
        /// </returns>
        [HttpGet("GetSingle/{id}")]
        public IActionResult GetSingle(int id) 
        {
            var category = _ctx.Category.FirstOrDefault(c => c.Id == id);
            if(category == null) return StatusCode(404, "Categoria non trovata.");
            return Ok(_mapper.MapEntityToDto(category));
        }

        //GET: api/category/GetSingleWithDetails/5
        /// <summary>
        /// Restituisce una categoria con il dettaglio dei contatti associati.
        /// </summary>
        /// <param name="id">Identificatore della categoria da recuperare.</param>
        /// <returns>
        /// Una risposta HTTP 200 con categoria e contatti;
        /// HTTP 404 se la categoria non esiste.
        /// </returns>
        [HttpGet("GetSingleWithDetails/{id}")]
        public IActionResult GetSingleWithDetails(int id)
        {
            var category = _ctx.Category
        .Include(c => c.Groups)
            .ThenInclude(g => g.Contact)
        .FirstOrDefault(c => c.Id == id);
            if (category == null) return StatusCode(404, "Categoria non trovata.");

            var result = new
            {
                CategoryId = category.Id,
                CategoryDescription = category.Description,
                Contacts = category.Groups
                    .Where(g => g.Contact != null)
                    .Select(g => new
                    {
                        g.Contact.Id,
                        g.Contact.Name,
                        g.Contact.Surname
                        
                    })
                    .ToList()
            };

            return Ok(result);
        }


        //POST: api/category/Create
        /// <summary>
        /// Crea una nuova categoria.
        /// </summary>
        /// <param name="dto">Dati della categoria da creare.</param>
        /// <returns>
        /// Una risposta HTTP 201 in caso di creazione riuscita;
        /// HTTP 400 in caso di errore durante la creazione.
        /// </returns>
        [HttpPost("Create")]
        public IActionResult Create(CategoryCreateDto dto)
        {
            if (DescriptionExists(dto.Description))
                return Conflict("Esiste già una categoria con la stessa Description.");

            var category = _mapper.MapDtoToEntity(dto);

            try
            {
                _ctx.Category.Add(category);
                _ctx.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Errore durante la creazione della Categoria: {ex.Message}.");
            }

            return StatusCode(201, "Categoria creata correttamente!");
        }


        //PUT: api/category/Update/5
        /// <summary>
        /// Aggiorna i dati di una categoria esistente.
        /// </summary>
        /// <param name="id">Identificatore della categoria da aggiornare.</param>
        /// <param name="dto">Nuovi dati della categoria.</param>
        /// <returns>
        /// Una risposta HTTP 200 con la categoria aggiornata;
        /// HTTP 404 se non trovata;
        /// HTTP 406 in caso di errore durante l'aggiornamento.
        /// </returns>
        [HttpPut("Update/{id}")]
        public IActionResult Update(int id, CategoryCreateDto dto)
        {
            var category = _ctx.Category.FirstOrDefault(c => c.Id == id);
            if (category == null) return StatusCode(404, "Categoria non trovata.");

            if (DescriptionExists(dto.Description, id))
                return Conflict("Esiste già una categoria con la stessa Description.");

            category.Description = dto.Description;

            try
            {
                _ctx.SaveChanges();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return Conflict($"Conflitto durante la modifica della Categoria: {ex.Message}.");
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Errore durante la modifica della Categoria: {ex.Message}.");
            }

            var updated = _ctx.Category.FirstOrDefault(c => c.Id == category.Id);
            return Ok(_mapper.MapEntityToDto(updated!));
        }


        //DELETE: api/category/Delete/5
        /// <summary>
        /// Elimina una categoria se non è associata a gruppi.
        /// </summary>
        /// <param name="id">Identificatore della categoria da eliminare.</param>
        /// <returns>
        /// Una risposta HTTP 204 se eliminata;
        /// HTTP 404 se non trovata;
        /// HTTP 409 se la categoria è in uso;
        /// HTTP 422 in caso di errore in fase di eliminazione.
        /// </returns>
        [HttpDelete("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            var category = _ctx.Category.FirstOrDefault(c => c.Id == id);
            if (category == null)
                return StatusCode(404, "Categoria non trovata.");

            bool isInUse = _ctx.Groups.Any(g => g.IdCategory == id);
            if (isInUse)
                return Conflict("Impossibile eliminare: la categoria è attualmente assegnata a uno o più contatti.");
            try
            {
                _ctx.Category.Remove(category);
                _ctx.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(409, $"Errore durante l'eliminazione della categoria: {ex.Message}");
            }

            return NoContent();
        }

        // =====ENDPOINT SPECIALE=====
        //GET: api/category/GetContactsAndCompanyByCategory/id
        /// <summary>
        /// Restituisce i contatti raggruppati per azienda per una categoria specifica.
        /// </summary>
        /// <param name="id">Identificatore della categoria.</param>
        /// <returns>
        /// Una risposta HTTP 200 con aziende e contatti appartenenti alla categoria;
        /// HTTP 404 se la categoria non esiste.
        /// </returns>
        [HttpGet("GetContactsAndCompanyByCategory/{id}")]
        public IActionResult GetContactsAndCompanyByCategory(int id) 
        {
            var category = _ctx.Category.Include(c => c.Groups)
                .ThenInclude(c => c.Contact)
                .ThenInclude(c => c.Company)
                .SingleOrDefault(c=>c.Id==id);


            if (category == null)
                return StatusCode(404, "Categoria non trovata");

            var contacts = category.Groups
                            .Where(g => g.Contact != null && g.Contact.Company != null)
                            .Select(g => g.Contact);

            var grouped = contacts
                .GroupBy(c => new { c.Company.Id, c.Company.Denomination })
                .Select(group => new
                {
                    CompanyId = group.Key.Id,
                    CompanyName = group.Key.Denomination,
                    Contacts = group.Select(contact => new
                    {
                        contact.Id,
                        contact.Name,
                        contact.Surname
                        
                    }).ToList()
                }).ToList();

            var result = new
            {
                CategoryId = category.Id,
                CategoryDescription = category.Description,
                Companies = grouped
            };
            return Ok(result);


        }

        #endregion

    }
}
