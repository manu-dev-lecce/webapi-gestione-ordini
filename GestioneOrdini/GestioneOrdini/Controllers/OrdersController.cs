using GestioneOrdini.BL.Interfaces;
using GestioneOrdini.Models.Dto.Order;
using Microsoft.AspNetCore.Mvc;

namespace GestioneOrdini.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        // Costruttore per iniettare il servizio
        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        /// <summary>
        /// Restituisce tutti gli ordini.
        /// </summary>
        [HttpGet]
        public IActionResult GetAll()
        {
            var orders = _orderService.GetAll();
            return Ok(orders);
        }

        /// <summary>
        /// Restituisce un ordine per ID.
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var order = _orderService.GetById(id);
            if (order == null)
                return NotFound($"Ordine con ID {id} non trovato.");
            return Ok(order);
        }

        /// <summary>
        /// Aggiunge un nuovo ordine.
        /// </summary>
        [HttpPost]
        public IActionResult Create([FromBody] OrderCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var createdOrder = _orderService.Add(dto);
                return CreatedAtAction(nameof(GetById), new { id = createdOrder.Id }, createdOrder);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Aggiorna un ordine esistente.
        /// </summary>
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] OrderUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updatedOrder = _orderService.Update(id, dto);
                if (updatedOrder == null)
                    return NotFound($"Ordine con ID {id} non trovato.");
                return Ok(updatedOrder);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Elimina un ordine.
        /// </summary>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var result = _orderService.Delete(id);
            if (!result)
                return NotFound($"Ordine con ID {id} non trovato.");
            return NoContent();
        }
    }
}
