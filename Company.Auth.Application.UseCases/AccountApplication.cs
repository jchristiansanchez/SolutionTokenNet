using AutoMapper;
using Company.Auth.Application.Common;
using Company.Auth.Application.Interface.Persistence.Repositories;
using Company.Auth.Application.Interface.Services;
using Company.Auth.Application.UseCases.Dtos.Rol;
using Company.Auth.Application.UseCases.Dtos.User;
using Company.Auth.Cross.Common;
using Company.Auth.Domain;
using Microsoft.Extensions.Configuration;

namespace Company.Auth.Application.UseCases
{
    public class AccountApplication : IAccountApplication
    {
        private readonly IUserRepository _userRepository;
        private readonly IRolRepository _rolRepository;

        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;

        private readonly IHashService _hashService;

        private readonly ITokenService _tokenService;

        public AccountApplication(IUserRepository userRepository, 
                                    IRolRepository rolRepository, 
                                    IMapper mapper, 
                                    IConfiguration configuration, 
                                    IHashService hashService,
                                    ITokenService tokenService)
        {
            _userRepository = userRepository;
            _rolRepository = rolRepository;
            _mapper = mapper;
            _configuration = configuration;
            _hashService = hashService;
            _tokenService = tokenService;
        }

        public async Task<ResponseT<List<RolDto>>> GetAllRol()
        {
            var response = new ResponseT<List<RolDto>>();

            var result = await _rolRepository.GetAllRol();
            if (result.Count > 0)
            {
                response.IsSuccess = true;
                response.Data = _mapper.Map<List<RolDto>>(result);
            }

            return response;
        }

        public async Task<ResponseT<UserDto>> GetUserById(int id)
        {
            var response = new ResponseT<UserDto>();

            var userEntity = await _userRepository.GetEntityByIdAsync(id);

            response.Data = _mapper.Map<UserDto>(userEntity);
            if (response.Data != null)
            {
                response.IsSuccess = true;
                response.Message = "Consulta Exitosa!!!";
            }
            else
            {
                response.IsSuccess = false;
                response.Message = "No se encuentra la categoria";
            }
            return response;
        }

        public async Task<ResponseT<int>> InsertRolAsync(CreateRolDto rolDto)
        {
            var response = new ResponseT<int>();

            var rol = _mapper.Map<Rol>(rolDto);
            var result = await _rolRepository.AddRol(rol);
            response.Data = result;

            return response;
        }

        public async Task<ResponseT<UserTokenDto>> InsertUserAsync(CreateUserDto userDto)
        {
            var response = new ResponseT<UserTokenDto>();

            var userToken = new UserTokenDto();

            userDto.Password = userDto.Email;
            // Modificar el pass a hash
            var resultHashDTO = _hashService.GenerateHash(userDto.Password);

            var user = _mapper.Map<User>(userDto);
            user.HashPassword = resultHashDTO.Hash;
            user.Salt = resultHashDTO.Sal;
            var result = await _userRepository.AddEntityAsync(user);

            if (result != null)
            {
                var tokenDto = _tokenService.GenerateToken(result.Email, result.Id.ToString(), []);
                userToken.Token = tokenDto.Token;
                userToken.Expiracion = tokenDto.Expiracion;

                userToken.Email = result.Email;
                userToken.UserId = result.Id;

                response.Data = userToken;
                response.IsSuccess = true;
                response.Message = "Registro Exitoso!!!";
            }

            return response;
        }

        public async Task<ResponseT<UserTokenDto>> InsertUserListRolAsync(CreateUserRolDto userListRolDto)
        {

            var response = new ResponseT<UserTokenDto>();
            var userToken = new UserTokenDto();

            if (userListRolDto.ListRol.Count == 0)
            {
                response.Data = userToken;
                response.IsSuccess = false;
                response.Message = "No se ha seleccionado ningún rol.";

                return response;
            }
            if (string.IsNullOrEmpty(userListRolDto.Password))
                userListRolDto.Password = userListRolDto.Email;

            var resultHashDTO = _hashService.GenerateHash(userListRolDto.Password);
           
            var userDomain = _mapper.Map<User>(userListRolDto);

            userDomain.HashPassword = resultHashDTO.Hash;
            userDomain.Salt = resultHashDTO.Sal;

            var resultEntity = await _userRepository.AddEntityAsync(userDomain);

            if (resultEntity != null)
            {
                var userRoles = await _userRepository.GetUserWithRol(resultEntity);

                var listDescriptionRol = userRoles.UsersRoles.Select(x => x.Rol.Description).ToList();

                var tokenDto = _tokenService.GenerateToken(resultEntity.Email, resultEntity.Id.ToString(), listDescriptionRol);

                userToken.Token = tokenDto.Token;
                userToken.Expiracion = tokenDto.Expiracion;

                userToken.Email = resultEntity.Email;
                userToken.UserId = resultEntity.Id;

                response.Data = userToken;
                response.IsSuccess = true;
                response.Message = "Registro Exitoso!!!";
            }

            return response;
        }

        public async Task<ResponseT<UserTokenDto>> Login(ValidateUserDto userDto)
        {
            var response = new ResponseT<UserTokenDto>();

            //var resultHashDTO = _hashService.GenerateHash("Admin123!");

            //Console.WriteLine("HASH PARA SQL: " + Convert.ToBase64String(resultHashDTO.Hash));
            //Console.WriteLine("SALT PARA SQL: " + Convert.ToBase64String(resultHashDTO.Sal));

            var userValidate = await _userRepository.ValidateUserByEmail(userDto.Email);

            if (userValidate is null)
            {
                response.IsSuccess = false;
                response.Message = "El usuario no se encuentra registrado.";
                return response;
            }

            bool isPasswordValid = _hashService.ValidatePassword(userDto.Password, userValidate.HashPassword, userValidate.Salt);

            if (!isPasswordValid)
            {
                response.IsSuccess = false;
                response.Message = "Email o contraseña es incorrecta";
                return response;
            }

            var roles = userValidate.UsersRoles.Select(r => r.Rol.Description).ToList();
         
            var tokenDto = _tokenService.GenerateToken(userValidate.Email, userValidate.Id.ToString(), roles);

            var userToken = new UserTokenDto()
            {
                Token = tokenDto.Token,
                Expiracion = tokenDto.Expiracion,
                Email = userValidate.Email,
                UserId = userValidate.Id
            };

            response =  new ResponseT<UserTokenDto>
            {
                IsSuccess = true,
                Message = "Login exitoso",
                Data = userToken
            };

            return response;
        }
        
    }
}
