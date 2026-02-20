namespace Company.Auth.Application.Common
{
    public class UserTokenDto : TokenDto
    {
        public int UserId { get; set; }
        public string Email { get; set; }
    }
}
