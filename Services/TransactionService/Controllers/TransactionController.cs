using Microsoft.AspNetCore.Mvc;
using TransactionService.Core.Dtos.Request;
using TransactionService.Services.Interfaces;

namespace TransactionService.Controllers
{
    [ApiController]
    [Route("api/transactions")]
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _transactionService.GetAll();
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var result = await _transactionService.GetAsync(id);
            if (result.Status) return Ok(result);
            return NotFound(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTransactionRequestModel model)
        {
            var result = await _transactionService.CreateAsync(model);
            if (result.Status) return Ok(result);
            return BadRequest(result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTransactionRequestModel model)
        {
            if (id != model.Id) return BadRequest("Route id and body id must match.");
            var result = await _transactionService.UpdateAsync(model);
            if (result.Status) return Ok(result);
            return BadRequest(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _transactionService.SoftDeleteAsync(id);
            if (result.Status) return NoContent();
            return NotFound(result);
        }
    }
}
