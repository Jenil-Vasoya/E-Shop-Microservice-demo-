using System;

namespace Product.Application.DTOs
{
    /// <summary>
    /// Request DTO for retrieving a paginated, filtered, and searched list of products.
    /// </summary>
    public class GetProductsRequest
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public Guid? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? Search { get; set; }
    }
}
