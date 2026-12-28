using Domain.Common;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Domain.Entities.Products
{
    public class Product :BaseEntity<int>
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;
        public decimal Price { get; set; } = default!;


        public ProductType ProductType { get; set; } = default!;
        public int TypeId { get; set; } = default!;
        public int BrandId { get; set; } = default!;
        public ProductBrand ProductBrand { get; set; } = default!;
    }
}
