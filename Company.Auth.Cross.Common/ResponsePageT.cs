namespace Company.Auth.Cross.Common
{
    public class ResponsePageT<T>
    {
        public List<T> Items { get; set; } = [];
        public int TotalCount { get; set; }
    }
}
