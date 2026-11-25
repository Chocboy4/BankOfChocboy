using BankOfChocboy.Infrastructure.Repositories;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using BankOfChocboy.Application.DTOs;
using static BankOfChocboy.Application.Interfaces.IIncomingTransferRepository;

namespace BankOfChocboy.Infrastructure.Repositories
{
    public class IncomingTransferRepository : IIncomingTransferRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public IncomingTransferRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IncomingResult> CreditAsync(InterbankTransferRequestDto request)
        {
            using var connection = _connectionFactory.CreateConnection();
            if (connection.State != ConnectionState.Open) connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                try
                {
                    await connection.ExecuteAsync(
                        @"INSERT INTO IncomingTransfers
                          (Reference, SenderBankCode, SenderAccountNumber, RecipientAccountNumber, Amount)
                          VALUES
                          (@Reference, @SenderBankCode, @SenderAccountNumber, @RecipientAccountNumber, @Amount);",
                        request, transaction);
                }
                catch (SqlException ex) when (ex.Number is 2627 or 2601)
                {
                    transaction.Rollback();
                    return IncomingResult.Duplicate;
                }

                var credited = await connection.ExecuteAsync(
                    @"UPDATE Accounts SET Balance = Balance + @Amount
                      WHERE AccountNumber = @RecipientAccountNumber;",
                    request, transaction);

                if (credited != 1)
                {
                    transaction.Rollback();
                    return IncomingResult.AccountNotFound;
                }

                await connection.ExecuteAsync(
                    @"INSERT INTO Transactions
                      (Reference, SenderAccountNumber, RecipientAccountNumber, Amount,
                       TransactionType, TransactionCategory, Description, Status, AccountNumber)
                      VALUES
                      (@Reference, @SenderAccountNumber, @RecipientAccountNumber, @Amount,
                       'Credit', 'Transfer', @Description, 'Successful', @RecipientAccountNumber);",
                    new
                    {
                        request.Reference,
                        request.SenderAccountNumber,
                        request.RecipientAccountNumber,
                        request.Amount,
                        Description = $"Transfer from {request.SenderAccountNumber} at {request.SenderBankCode}"
                    },
                    transaction);

                transaction.Commit();
                return IncomingResult.Credited;
            }
            catch
            {
                try { transaction.Rollback(); } catch { }
                throw;
            }
        }
    }
}