using Application.Common;
using Application.Dtos;
using Application.Dtos.Products;
using Application.Dtos.ProductsDtos;
using Application.Dtos.ProductsDTtos;
using Domain.Contracts;
using Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Contracts.Products
{
    public interface IProductServices
    {
        //Get All Products
        Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct);
        Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync( CancellationToken ct);    

        // specification
        Task<Result<StandardResponse<ProductDto>>> GetAllProductsAsync(ProductQueryParams param, CancellationToken ct);
        Task<Result<ProductDto?>> GetProductByIdAsync(int id, CancellationToken ct);

    }
}
