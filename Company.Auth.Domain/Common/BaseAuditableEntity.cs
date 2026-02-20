namespace Company.Auth.Domain.Common
{
    public abstract class BaseAuditableEntity : BaseEntity
    {
        public string UserCreation { get; set; }
        public DateTime DateCreation { get; set; }
        public string? UserModification { get; set; }
        public DateTime? DateModification { get; set; }
        public bool RowStatus = true;
    }
}
