using BankOfChocboy.Application.DTOs;

namespace BankOfChocboy.Application.Interfaces
{
    public interface IDataVendRepository
    {
        Task<bool> RecordAsync(DataVendRequestDto request);
    }
}