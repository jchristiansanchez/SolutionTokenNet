using Company.Auth.Application.Common;
using Company.Auth.Application.UseCases.Dtos.Rol;
using Company.Auth.Application.UseCases.Dtos.User;
using Company.Auth.Cross.Common;

namespace Company.Auth.Application.UseCases
{
    public interface IAccountApplication
    {
        Task<ResponseT<UserDto>> GetUserById(int id);
        Task<ResponseT<UserTokenDto>> InsertUserAsync(CreateUserDto userDto);
        Task<ResponseT<UserTokenDto>> Login(ValidateUserDto userDto);
        Task<ResponseT<List<RolDto>>> GetAllRol();
        Task<ResponseT<int>> InsertRolAsync(CreateRolDto rolDto);
        Task<ResponseT<UserTokenDto>> InsertUserListRolAsync(CreateUserRolDto userListRolDto);
    }
}
