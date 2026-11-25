using BankOfChocboy.Application.DTOs;
using BankOfChocboy.Application.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;

namespace BankOfChocboy.Infrastructure.Repositories
{
    public class DataVendRepository : IDataVendRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public DataVendRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<bool> RecordAsync(DataVendRequestDto request)
        {
            using var connection = _connectionFactory.CreateConnection();

            try
            {
                const string sql = @"
                    INSERT INTO DataVends
                    (
                        Reference,
                        RequesterBankCode,
                        PhoneNumber,
                        Network,
                        PlanCode
                    )
                    VALUES
                    (
                        @Reference,
                        @RequesterBankCode,
                        @PhoneNumber,
                        @Network,
                        @PlanCode
                    );";

                await connection.ExecuteAsync(sql, request);
                return true;
            }
            catch (SqlException ex) when (ex.Number is 2627 or 2601)
            {
                return false;
            }
        }
    }
}