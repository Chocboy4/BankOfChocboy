namespace BankOfChocboy.Application.DTOs
{
    public class DataVendRequestDto
    {
        public string Reference { get; set; } = string.Empty;
        public string RequesterBankCode { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Network { get; set; } = string.Empty;
        public string PlanCode { get; set; } = string.Empty;
    }
}