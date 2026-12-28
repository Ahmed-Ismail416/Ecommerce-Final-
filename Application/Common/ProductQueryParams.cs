namespace Application.Common
{
    public class ProductQueryParams
    {
        public int? BrandId { get; set; }
        public int? TypeId { get; set; }
        public ProductSortOptions? Sort { get; set; }
        public string? Search { get; set; }
        private int _pageSize = 5;
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > 10 ? 10 : value;
        }
        public int PageIndex { get; set; } = 1;
    }
    public enum ProductSortOptions
    {
        NameAsc =1,
        NameDesc = 2,
        PriceAsc = 3,
        PriceDesc = 4
    }
}