using System.Data;

namespace Company.Auth.Application.Interface.Persistence.Context
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}
