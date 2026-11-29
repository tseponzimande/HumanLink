namespace HumanLink.Application.DTOs.Cases
{
    public class MyCasesQueryParams : PaginationParams
    {
        public CaseStatus? Status { get; set; }
    }
}
