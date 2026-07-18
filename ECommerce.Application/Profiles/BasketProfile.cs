using AutoMapper;
using ECommerce.Application.DTOs;
using ECommerce.Application.DTOs.BasketDtos;
using ECommerce.Domin.Entities.Basket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Profiles
{
    public class BasketProfile : Profile
    {
        public BasketProfile()
        {
            CreateMap<CustomerBasket, BasketDto>().ReverseMap();
            CreateMap<BasketItem , BasketItemsDto>().ReverseMap();  
        }
    }
}
