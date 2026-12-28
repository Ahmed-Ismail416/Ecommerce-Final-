using Application.Contracts;
using Application.Contracts.Authientication;
using Application.Contracts.Basket;
using Application.Contracts.Products;
using Application.Services;
using Application.Services.Authentication;
using Application.Services.Basket;
using Application.Services.Products;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using Microsoft.IdentityModel.Tokens;


namespace Application
{
    public static  class ApplicationsServicesRegestriation
    {
        public static IServiceCollection AddApplciationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(c => { },typeof(ApplicationsServicesRegestriation).Assembly);
            services.AddScoped<IProductServices, ProductsServices>();
            services.AddScoped<IBasketService, BasketService>();
            services.AddScoped<ICacheService, CacheServcie>();
            services.AddScoped<IAuthenticationService, AuthenticationService>();


            return services;
        }
    }
}
