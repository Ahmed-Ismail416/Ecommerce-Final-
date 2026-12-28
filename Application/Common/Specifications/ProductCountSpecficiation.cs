using Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Specifications
{
    internal class ProductCountSpecficiation:BaseSpecification<Product,int>
    {
        public ProductCountSpecficiation(ProductQueryParams param): base(p => (!param.BrandId.HasValue || p.BrandId == param.BrandId.Value)
                           && (!param.TypeId.HasValue || p.TypeId == param.TypeId)
                           && (string.IsNullOrWhiteSpace(param.Search) || p.Name.ToLower().Contains(param.Search.ToLower())))

        {

        }
    }
}
