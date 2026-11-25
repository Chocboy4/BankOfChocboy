using Microsoft.Data.SqlClient;

namespace  BankOfChocboy.Infrastructure
{
    public interface IDbConnectionFactory
    {
        SqlConnection CreateConnection();
    }
}
