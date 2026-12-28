using Application.Common;
using Application.Common.Specifications;
using Application.Contracts.Products;
using Application.Dtos;
using Application.Dtos.Products;
using Application.Dtos.ProductsDtos;
using Application.Dtos.ProductsDTtos;
using AutoMapper;
using Domain.Contracts;
using Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.Products
{
    public class ProductsServices(IUnitOfWork unitOfWork, IMapper mapper) : IProductServices
    {
        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct)
        {
            var Brands = await  unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync(null!,ct);
            var BrandsDto = mapper.Map<IReadOnlyList<BrandDto>>(Brands);
            return Result<IReadOnlyList<BrandDto>>.Ok(BrandsDto);
        }


        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync( CancellationToken ct )
        {
            var Types  =await  unitOfWork.GetRepository<ProductType, int>().GetAllAsync(null!,ct);
            var TypesDto = mapper.Map<IReadOnlyList<TypeDto>>(Types);
            return Result<IReadOnlyList<TypeDto>>.Ok(TypesDto);
        }


        public async Task<Result<StandardResponse<ProductDto>>> GetAllProductsAsync(ProductQueryParams param, CancellationToken ct)
        {
            var spec = new ProductWithBrandAdnTypeSpecification(param);
            var products = await unitOfWork.GetRepository<Product, int>().GetAllAsync(spec,ct);
            var productdto = mapper.Map<IReadOnlyList<ProductDto>>(products);
            var CountOfAllProducts = await unitOfWork.GetRepository<Product, int>().CountAsync(new ProductCountSpecficiation(param),ct);
            var standartResult = new StandardResponse<ProductDto>(param.PageIndex, param.PageSize, CountOfAllProducts, productdto);
            return  Result<StandardResponse<ProductDto>>.Ok(standartResult);
        }

        public async Task<Result<ProductDto?>> GetProductByIdAsync(int id, CancellationToken ct)
        {
            var spec = new ProductWithBrandAdnTypeSpecification(id);
            var product = await unitOfWork.GetRepository<Product, int>().GetByIdAsync(spec,ct);

            if (product is null)
                return Error.NotFound("Product.NotFound",$"Prouct with {id} not found");
            return  mapper.Map<ProductDto>(product);
          
        }
    }
}
