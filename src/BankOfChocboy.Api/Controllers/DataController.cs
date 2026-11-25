using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using BankOfChocboy.Application.DTOs;
using BankOfChocboy.Application.DTOs;
using BankOfChocboy.Application.Interfaces;
using BankOfChocboy.Application.Services;

namespace  BankOfChocboy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DataController : ControllerBase
    {
        private readonly IDataPurchaseService _dataPurchaseService;

        public DataController(IDataPurchaseService dataPurchaseService)
        {
            _dataPurchaseService = dataPurchaseService;
        }


        [HttpGet("Plans")]
        public ActionResult<IEnumerable<NetworkPlansDto>> GetAvailableDataPlans()
        {
            var plans = _dataPurchaseService.GetAvailableDataPlans();
            return Ok(plans);
        }

        [HttpPost("Purchase")]
        public async Task<ActionResult<DataPurchaseResponseDto>> PurchaseAsync([FromBody] DataPurchaseRequestDto request)
        {
            var accountNumber = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if(string.IsNullOrWhiteSpace(accountNumber))
            {
                return Unauthorized("Account number is required.");
            }

            if (request == null)
            {
                return BadRequest("Purchase request is required.");
            }

            var response = await _dataPurchaseService.PurchaseDataAsync(accountNumber, request);

            if(response.Status != "Success")
            {
                return BadRequest(response);
            }


            return Ok(response);
        }

        [AllowAnonymous]
        [ServiceFilter(typeof(BankOfChocboy.Filters.InterbankApiKeyFilter))]
        [HttpPost("Vend")]
        public async Task<IActionResult> Vend(
    [FromBody] DataVendRequestDto request,
    [FromServices] IDataVendRepository repository)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.Reference) ||
                string.IsNullOrWhiteSpace(request.PhoneNumber) ||
                string.IsNullOrWhiteSpace(request.PlanCode) ||
                !string.Equals(
                    request.RequesterBankCode,
                    "TatumBank",
                    StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new
                {
                    status = "Failed",
                    message = "Invalid data vending request."
                });
            }

            var planCode = request.PlanCode.Trim().ToUpperInvariant();

            if (!DataPlanCatalog.TryGet(planCode, out var plan) ||
                !string.Equals(
                    plan.Network,
                    request.Network?.Trim(),
                    StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new
                {
                    status = "Failed",
                    message = "Invalid data plan for this network."
                });
            }

            request.PlanCode = planCode;
            request.Network = plan.Network;

            var recorded = await repository.RecordAsync(request);

            if (!recorded)
            {
                return Conflict(new
                {
                    status = "Failed",
                    message = "This reference has already been processed."
                });
            }

            return Accepted(new
            {
                status = "Pending",
                reference = request.Reference,
                message = "Data vending request recorded and awaiting fulfilment."
            });
        }
    }
}
