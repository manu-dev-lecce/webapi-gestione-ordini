using GestioneOrdini.BL.Interfaces;
using GestioneOrdini.Models.Dto.Customer;
using Microsoft.AspNetCore.Mvc;

namespace GestioneOrdini.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        // Iniezione del servizio tramite costruttore
        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        /// <summary>
        /// Restituisce tutti i clienti.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _customerService.GetAllAsync();
            return Ok(customers);
        }

        /// <summary>
        /// Restituisce un cliente tramite ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _customerService.GetByIdAsync(id);
            if (customer == null)
                return NotFound($"Cliente con ID {id} non trovato.");

            return Ok(customer);
        }

        /// <summary>
        /// Crea un nuovo cliente.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CustomerCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var createdCustomer = await _customerService.AddAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = createdCustomer.Id }, createdCustomer);
            }
            catch (ArgumentException ex)
            {
                // Ad esempio: email già esistente
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Aggiorna un cliente esistente.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CustomerUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updatedCustomer = await _customerService.UpdateAsync(id, dto);
                if (updatedCustomer == null)
                    return NotFound($"Cliente con ID {id} non trovato.");

                return Ok(updatedCustomer);
            }
            catch (ArgumentException ex)
            {
                // Ad esempio: email duplicata
                return BadRequest(ex.Message); 
            }
        }

        /// <summary>
        /// Elimina un cliente.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _customerService.DeleteAsync(id);
            if (!deleted)
                return NotFound($"Cliente con ID {id} non trovato.");

            return NoContent();
        }
    }
}
