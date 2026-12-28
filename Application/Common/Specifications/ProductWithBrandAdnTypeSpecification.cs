using Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Specifications
{
    public class ProductWithBrandAdnTypeSpecification :BaseSpecification<Product,int>
    {
        // for all products
        public ProductWithBrandAdnTypeSpecification(ProductQueryParams param) :
            base(p => (!param.BrandId.HasValue || p.BrandId == param.BrandId.Value)
                           && (!param.TypeId.HasValue || p.TypeId == param.TypeId)
                           && (string.IsNullOrWhiteSpace(param.Search) || p.Name.ToLower().Contains( param.Search.ToLower())))
        {
            AddIncludeExpressions(p => p.ProductBrand);
            AddIncludeExpressions(p => p.ProductType);
            switch(param.Sort)
            {
                case ProductSortOptions.NameAsc:
                    ApplyOrderBy(p => p.Name);
                    break;
                case ProductSortOptions.NameDesc:
                    ApplyOrderByDesc(p => p.Name);
                    break;
                case ProductSortOptions.PriceAsc:
                    ApplyOrderBy(p => p.Price);
                    break;
                case ProductSortOptions.PriceDesc:
                    ApplyOrderByDesc(p => p.Price);
                    break;
            }
            ApplyPagination(param.PageSize, param.PageIndex);
        }
        //for specific product wit {ID}
        public ProductWithBrandAdnTypeSpecification(int id):base(p => p.Id == id)
        {
            AddIncludeExpressions(p => p.ProductBrand);
            AddIncludeExpressions(p => p.ProductType);
        }
    }
}
