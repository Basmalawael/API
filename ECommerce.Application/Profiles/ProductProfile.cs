using AutoMapper;
using ECommerce.Application.DTOs.Product;
using ECommerce.Domin.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Profiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<ProductBrand, BrandDto>();
            CreateMap<ProductType, TypeDto>();
            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.ProductBrand , opt => opt.MapFrom(scr => scr.ProductBrand .Name))
                .ForMember(dest => dest.ProductType, opt => opt.MapFrom(scr => scr.ProductType.Name));


        }
    }
}
