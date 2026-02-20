using AutoMapper;
using Company.Auth.Application.UseCases.Dtos.Rol;
using Company.Auth.Application.UseCases.Dtos.User;
using Company.Auth.Domain;

namespace Company.Auth.Application.UseCases.Mappings
{
    public class MappingsProfile : Profile
    {
        public MappingsProfile()
        {
            //TODO: hacer que los campos de DTO contenga nombres diferentes que el entity
            CreateMap<User, CreateUserDto>().ReverseMap();
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<User, ValidateUserDto>().ReverseMap();

            CreateMap<Rol, RolDto>().ReverseMap();
            CreateMap<Rol, CreateRolDto>().ReverseMap();

            CreateMap<CreateUserRolDto, User>()
                    .ForMember(x => x.UsersRoles, options => options.MapFrom(MapUserRolesCreacion));
           
        }
        private List<UserRol> MapUserRolesCreacion(CreateUserRolDto userRolDto, User user)
        {
            var resultado = new List<UserRol>();
            if (userRolDto.ListRol == null) { return resultado; }

            foreach (var rol in userRolDto.ListRol)
            {
                resultado.Add(new UserRol() { RolId = rol });
            }

            return resultado;
        }
    }
}
