namespace HumanLink.Domain.Entities
{
    public class CasePhoto : BaseEntity
    {
        public Guid MissingPersonCaseId { get; set; }
        public MissingPersonCase MissingPersonCase { get; set; } = null!;
        public string PhotoUrl { get; set; } = string.Empty;
        public bool IsMain { get; set; }
    }
}
