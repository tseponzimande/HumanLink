namespace HumanLink.Application.DTOs.Common
{
    public class PaginationParams
    {
        private int _pageNumber = PaginationDefaults.PageNumber;
        private int _pageSize = PaginationDefaults.PageSize;

        public int PageNumber
        {
            get => _pageNumber;
            set => _pageNumber = value < 1 ? PaginationDefaults.PageNumber : value;
        }

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value < 1 ? PaginationDefaults.PageSize : Math.Min(value, PaginationDefaults.MaxPageSize);
        }
    }
}