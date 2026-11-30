using System;
using System.Collections.Generic;
using System.Text;

namespace BankOfChocboy.Domain.Models
{
    public class AirtimeSale
    {
        public int Id { get; set; }
        public string Reference { get; set; } = string.Empty;
        public string RequesterBankCode { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Network { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Pending";                 // Pending / Successful / Failed
        public string? FailureReason { get; set; }
        public string SettlementStatus { get; set; } = "Unsettled";     // Unsettled / Settled
        public DateTime? SettledAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
