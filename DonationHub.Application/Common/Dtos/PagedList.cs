using System.ComponentModel.DataAnnotations;

namespace DonationHub.Application.Common.Dtos
{
    public class PagedList<T> where T : class
    {

        public IReadOnlyList<T> Items { get; set; }

        public int PageNumber { get; set; }

        // attaked eno sha8al

        [MaxLength(50, ErrorMessageResourceName = "PageSizeTooLong")]

        public int PageSize { get; set; } = 20;

        public int TotalCount { get; set; }

        public int TotalPages { get; set; }
    }
}
