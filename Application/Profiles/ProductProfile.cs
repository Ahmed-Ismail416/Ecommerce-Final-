using Application.Dtos.Products;
using Application.Dtos.ProductsDtos;
using Application.Dtos.ProductsDTtos;
using AutoMapper;
using Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Application.Profiles
{
    internal class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<ProductBrand, BrandDto>();
            CreateMap<ProductType,TypeDto>();
            CreateMap<Product, ProductDto>()
                .ForMember(des => des.ProductBrand, opt => opt.MapFrom(src => src.ProductBrand.Name))
                .ForMember(des => des.ProductType, opt => opt.MapFrom(src => src.ProductType.Name));

        }
    }
}
