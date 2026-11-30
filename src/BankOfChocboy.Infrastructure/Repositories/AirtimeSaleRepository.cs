using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankOfChocboy.Infrastructure.Repositories
{
    public class AirtimeSaleRepository : IAirtimeSaleRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public AirtimeSaleRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<bool> TryCreatePendingAsync(string reference, string bankCode,
    string phone, string network, decimal amount, string settlementStatus)
        {
            using var connection = _connectionFactory.CreateConnection();
            try
            {
                await connection.ExecuteAsync(
                    @"INSERT INTO AirtimeSales (Reference, RequesterBankCode, PhoneNumber, Network, Amount, SettlementStatus)
              VALUES (@reference, @bankCode, @phone, @network, @amount);",
                    new { reference, bankCode, phone, network, amount, settlementStatus });
                return true;
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627) // duplicate reference
            {
                return false;
            }
        }

        public async Task MarkSuccessfulAsync(string reference)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.ExecuteAsync(
                @"UPDATE AirtimeSales SET Status = 'Successful', CompletedAt = SYSUTCDATETIME()
          WHERE Reference = @reference AND Status = 'Pending';", new { reference });
        }

        public async Task MarkFailedAsync(string reference, string reason)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.ExecuteAsync(
                @"UPDATE AirtimeSales SET Status = 'Failed', FailureReason = @reason, CompletedAt = SYSUTCDATETIME()
          WHERE Reference = @reference AND Status = 'Pending';", new { reference, reason });
        }

        public async Task<AirtimeSale?> GetByReferenceAsync(string reference)
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<AirtimeSale>(
                "SELECT * FROM AirtimeSales WHERE Reference = @reference;", new { reference });
        }
    }
}
