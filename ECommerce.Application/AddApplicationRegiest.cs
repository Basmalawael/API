using ECommerce.Application.Contracts;
using ECommerce.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application
{
    public static class AddApplicationRegiest
    {
        public static IServiceCollection AddAppService(this IServiceCollection services)
        {
            // اي كلاس بيتعامل مع ال Profile موجود في ال Assembly 
            services.AddAutoMapper(C => { }, typeof(AddApplicationRegiest).Assembly);
            services.AddScoped<IProductsService, ProductService>();
            services.AddScoped<IBasketService , BasketService>();
            services.AddScoped<ICacheService, CacheService>();
            services.AddScoped<IAuthenticationService, AuthenticationServices>();
            return services;

        }
    }
}
