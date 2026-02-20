namespace Company.Auth.Application.UseCases.Dtos
{
    public class ResultHashDto
    {
        public byte[] Hash { get; set; }
        public byte[] Sal { get; set; }
    }
}
