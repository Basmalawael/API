using ECommerce.Domin.Contracts;
using ECommerce.Infrastructure.Data;
using ECommerce.Infrastructure.DataSeeder;
using ECommerce.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure
{
  //Extention Method :

    public static class InfrastructureServiceRegister
    {
    
        public static IServiceCollection AddInfrastructureService(  this IServiceCollection Services , IConfiguration configuration)
        {
            Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });
            Services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
            Services.AddKeyedScoped<IDataSeeder, CatalogDataSeed>("Catalog");
            Services.AddScoped<IUnitOfWork, UnitOfWork>();

            return Services;
        }
    }
}
