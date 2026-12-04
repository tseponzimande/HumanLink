namespace HumanLink.Application.DTOs.Admin
{
    public class UserQueryParams : PaginationParams
    {
        public string? Search { get; set; }
        public string? Role { get; set; }
        public bool? IsActive { get; set; }
    }
}
