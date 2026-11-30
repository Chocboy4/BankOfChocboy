using Dapper;
using Microsoft.AspNetCore.Connections;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BankOfChocboy.Infrastructure.Repositories
{
    public class SettlementRepository : ISettlementRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public SettlementRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<SettlementResult> ReceiveAsync(SettlementRequestDto request)
        {
            using var connection = _connectionFactory.CreateConnection();
            if (connection.State != ConnectionState.Open) connection.Open();
            using var tx = connection.BeginTransaction();

            try
            {
                // 1. Record the batch first; a repeated BatchId fails on the unique index
                await connection.ExecuteAsync(
                    @"INSERT INTO SettlementReceipts (BatchId, RequesterBankCode, Amount)
              VALUES (@BatchId, @RequesterBankCode, @Amount);", request, tx);

                // 2. What does this bank actually owe? Must equal the amount sent.
                var owed = await connection.ExecuteScalarAsync<decimal?>(
                    @"SELECT SUM(Amount) FROM AirtimeVends WITH (UPDLOCK, HOLDLOCK)
              WHERE RequesterBankCode = @RequesterBankCode AND SettlementStatus = 'Unsettled';",
                    request, tx) ?? 0;

                if (owed != request.Amount)
                {
                    tx.Rollback();
                    return SettlementResult.AmountMismatch;
                }

                // 3. Credit the settlement account (exactly one row must exist)
                var credited = await connection.ExecuteAsync(
                    @"UPDATE Accounts SET Balance = Balance + @Amount
              WHERE AccountType = 'Settlement';", request, tx);

                if (credited != 1)
                {
                    tx.Rollback();
                    return SettlementResult.AccountNotFound;
                }

                // 4. Mark those vends settled
                await connection.ExecuteAsync(
                    @"UPDATE AirtimeVends
              SET SettlementStatus = 'Settled', SettledAt = SYSUTCDATETIME(), SettlementBatchId = @BatchId
              WHERE RequesterBankCode = @RequesterBankCode AND SettlementStatus = 'Unsettled';",
                    request, tx);

                tx.Commit();
                return SettlementResult.Received;
            }
            catch (SqlException ex) when (ex.Number is 2627 or 2601)
            {
                try { tx.Rollback(); } catch { }
                return SettlementResult.Duplicate;   // this batch was already received
            }
            catch
            {
                try { tx.Rollback(); } catch { }
                throw;
            }
        }
    }
}
