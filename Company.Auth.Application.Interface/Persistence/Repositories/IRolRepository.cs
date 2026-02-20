using Company.Auth.Domain;

namespace Company.Auth.Application.Interface.Persistence.Repositories
{
    public interface IRolRepository
    {
        Task<int> AddRol(Rol user);
        Task<List<Rol>> GetAllRol();
    }
}
