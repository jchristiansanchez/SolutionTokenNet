using Company.Auth.Application.UseCases.Dtos;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System.Security.Cryptography;

namespace Company.Auth.Application.UseCases
{
    public class HashService : IHashService
    {
        public ResultHashDto GenerateHash(string password)
        {
            var salt = new byte[16];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(salt);

            return GenerateHash(password, salt);
        }

        public ResultHashDto GenerateHash(string password, byte[] salt)
        {
            var hashBytes = KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 32
            );

            return new ResultHashDto
            {
                Hash = hashBytes, // ahora directamente byte[]
                Sal = salt
            };
        }

        public bool ValidatePassword(string passwordToCheck, byte[] hashFromDb, byte[] saltFromDb)
        {
            var hashBytes = KeyDerivation.Pbkdf2(
                password: passwordToCheck,
                salt: saltFromDb,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 32
            );

            // Comparación segura de bytes
            return CryptographicOperations.FixedTimeEquals(hashBytes, hashFromDb);
        }
    }
}
