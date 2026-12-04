namespace HumanLink.Application.DTOs.Cases
{
    public class CasePhotoDto
    {
        public Guid Id { get; set; }
        public string PhotoUrl { get; set; } = string.Empty;
        public bool IsMain { get; set; }
    }
}
