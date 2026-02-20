using Company.Auth.Application.UseCases.Dtos;

namespace Company.Auth.Application.UseCases
{
    public interface IHashService
    {
        public ResultHashDto GenerateHash(string password);
        public ResultHashDto GenerateHash(string password, byte[] salt);
        bool ValidatePassword(string passwordToCheck, byte[] hashFromDb, byte[] saltFromDb);
    }
}
