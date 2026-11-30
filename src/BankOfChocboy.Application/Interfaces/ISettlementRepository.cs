using System;
using System.Collections.Generic;
using System.Text;

namespace BankOfChocboy.Application.Interfaces
{
    public interface ISettlementRepository
    {
        public Task<SettlementResult> ReceiveAsync(SettlementRequestDto request);
    }
}
