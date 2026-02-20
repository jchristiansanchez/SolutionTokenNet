namespace Company.Auth.Application.UseCases.Dtos.User
{
    public class CreateUserRolDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public List<int> ListRol { get; set; }
    }
}
