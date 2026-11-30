using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BankOfChocboy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SettlementController : ControllerBase
    {
        private static readonly HashSet<string> KnownBanks =
        new(StringComparer.OrdinalIgnoreCase) { "TatumBank" };

        private readonly ISettlementRepository _repository;

        public SettlementController(ISettlementRepository repository) => _repository = repository;

        [HttpPost("Receive")]
        public async Task<IActionResult> Receive([FromBody] SettlementRequestDto request)
        {
            if (request == null || request.BatchId == Guid.Empty || request.Amount <= 0 ||
                !KnownBanks.Contains(request.RequesterBankCode ?? string.Empty))
                return BadRequest(new { status = "Failed", message = "Invalid settlement request." });

            var result = await _repository.ReceiveAsync(request);

            return result switch
            {
                SettlementResult.Received => Ok(new { status = "Successful", message = "Settlement received." }),
                SettlementResult.Duplicate => Ok(new { status = "Successful", message = "Settlement already received." }),
                SettlementResult.AmountMismatch => BadRequest(new { status = "Failed", message = "Amount does not match the unsettled airtime." }),
                SettlementResult.AccountNotFound => BadRequest(new { status = "Failed", message = "Settlement account not found." }),
                _ => StatusCode(500)
            };
        }
    }
}

