using System;
using System.Collections.Generic;
using System.Text;

namespace BankOfChocboy.Application.DTOs
{
    public class SettlementRequestDto
    {
        public Guid BatchId { get; set; }
        public string RequesterBankCode { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    public enum SettlementResult { Received, Duplicate, AmountMismatch, AccountNotFound }
}
