using BankOfChocboy.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankOfChocboy.Controllers
{
    [Route("api/accounts/lookup")]
    [ApiController]
    [AllowAnonymous]
    [ServiceFilter(typeof(Filters.InterbankApiKeyFilter))]
    public class InterbankAccountLookupController : ControllerBase
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ITatumBankClient _tatumBankClient;

        public InterbankAccountLookupController(IAccountRepository accountRepository, ITatumBankClient tatumBankClient)
        {
            _accountRepository = accountRepository;
            _tatumBankClient = tatumBankClient;
        }

        [HttpGet("{accountNumber}")]
        public async Task<IActionResult> LookUp(string accountNumber)
        {
            var account = await _accountRepository.GetAccountByNumberAsync(accountNumber.Trim());

            if (account == null)
            {
                return NotFound(new { status = "Failed", message = "Account not found." });
            }

            return Ok(new InterbankAccountLookupResponseDto
            {
                AccountHolderName = account.AccountHolderName,
                AccountNumber = account.AccountNumber
            });
        }

        [HttpGet("/interbank/lookup/{accountNumber}")]
        public async Task<IActionResult> InterBankLookUp(string accountNumber)
        {
            if(string.IsNullOrEmpty(accountNumber))
            {
                return BadRequest(new { status = "Failed", message = "Account number is required." });
            }

            var response = await _tatumBankClient.LookupAccountAsync(accountNumber.Trim());

            return response.Outcome switch
            {
                AccountLookupOutcome.Found => Ok(new
                {
                    accountNumber = accountNumber.Trim(),
                    accountHolderName = response.AccountHolderName
                }),
                AccountLookupOutcome.NotFound => NotFound(new { message = "Account not found at TatumBank." }),
                _ => StatusCode(503, new { message = "TatumBank is unavailable. Try again later." })
            };
        }
    }
}
