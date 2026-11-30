using System;
using System.Collections.Generic;
using System.Text;

namespace BankOfChocboy.Application.Interfaces
{
    public interface IAirtimeSaleRepository
    {
        Task<bool> TryCreatePendingAsync(string reference, string bankCode,
        string phone, string network, decimal amount, string settlementStatus);
        Task MarkSuccessfulAsync(string reference);
        Task MarkFailedAsync(string reference, string reason);
        Task<AirtimeSale?> GetByReferenceAsync(string reference);
    }
}
