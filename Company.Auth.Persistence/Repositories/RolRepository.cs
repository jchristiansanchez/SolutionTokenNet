using Company.Auth.Application.Interface.Persistence.Context;
using Company.Auth.Application.Interface.Persistence.Repositories;
using Company.Auth.Domain;
using Dapper;
using System.Data;

namespace Company.Auth.Persistence.Repositories
{
    public class RolRepository : IRolRepository
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;
        public RolRepository(IDbConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }
        public async Task<int> AddRol(Rol rol)
        {
            using var dbConnection = _dbConnectionFactory.CreateConnection();
            var p = new DynamicParameters();
            p.Add("@pDescription", rol.Description);
            var query = "ADD_ROL";

            var customers = await dbConnection.ExecuteAsync(query, p, commandType: CommandType.StoredProcedure);
            return customers;
        }

        public async Task<List<Rol>> GetAllRol()
        {
            using var dbConnection = _dbConnectionFactory.CreateConnection();
            var query = "RolList_SP";

            var rolList = await dbConnection.QueryAsync<Rol>(query, commandType: CommandType.StoredProcedure);
            return rolList.ToList();
        }
    }
}