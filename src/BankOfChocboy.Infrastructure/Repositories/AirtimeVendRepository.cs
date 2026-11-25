using BankOfChocboy.Application.DTOs;
using Dapper;
using Microsoft.Data.SqlClient;

namespace BankOfChocboy.Infrastructure.Repositories
{
    public class AirtimeVendRepository : IAirtimeVendRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public AirtimeVendRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<AirtimeVendResult> RecordAsync(AirtimeVendRequestDto request)
        {
            using var connection = _connectionFactory.CreateConnection();

            try
            {
                await connection.ExecuteAsync(
                    @"INSERT INTO AirtimeVends
                      (Reference, RequesterBankCode, PhoneNumber, Network, Amount)
                      VALUES
                      (@Reference, @RequesterBankCode, @PhoneNumber, @Network, @Amount);",
                    request);

                return AirtimeVendResult.Recorded;
            }
            catch (SqlException ex) when (ex.Number is 2627 or 2601)
            {
                
                return AirtimeVendResult.Duplicate;
            }
        }
    }
}