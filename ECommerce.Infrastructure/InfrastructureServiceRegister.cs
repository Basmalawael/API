using ECommerce.Application.Contracts;
using ECommerce.Domin.Contracts;
using ECommerce.Infrastructure.Data;
using ECommerce.Infrastructure.DataSeeder;
using ECommerce.Infrastructure.Entity;
using ECommerce.Infrastructure.Repository;
using ECommerce.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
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
        //  الفرق بين ال
        //  Add Scoped   : بيكريت في كل مره شغاله اوبجكت جديد  .. كل ريكوست رايح في اجكت جديد رايح 
        // Add Singelton : اوبجكت واحد خلال الابليكيشن 
    
        public static IServiceCollection AddInfrastructureService(  this IServiceCollection Services , IConfiguration configuration )
        {
            Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });

            Services.AddDbContext<AppIdentityDbcontext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("IdentityConnection"));
            });


            Services.AddKeyedScoped<IDataSeeder, CatalogDataSeed>("Catalog");
            Services.AddKeyedScoped<IDataSeeder , IdentityDataSeeder>("Identity");

            Services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
            Services.AddScoped<IUnitOfWork, UnitOfWork>();
            Services.AddSingleton<IConnectionMultiplexer>(confi =>
            {
                return ConnectionMultiplexer.Connect(configuration.GetConnectionString("RedisConnection")!);
            });
            Services.AddScoped<IBasketRepository, BasketRepository>();
            Services.AddScoped<IChaceRepository, CacheRepository>();

            Services.AddIdentityCore<ApplicationUser>()
                    .AddRoles<IdentityRole>()
                    .AddEntityFrameworkStores<AppIdentityDbcontext>();

            Services.AddScoped<IIdentityService, IdentityService>();
            Services.AddScoped<ITokenService, TokenService>();

            // Get Data From AppSetting : 

            var jwtSett = configuration.GetSection("JWT").Get<JWTSett>() 
                ?? throw new InvalidOperationException ("JWT Setting Empty ! ");

            Services.AddAuthentication(opt =>
            {
                opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;  // Success
                opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme; // Fail 
            }).AddJwtBearer(opt =>
            {
                opt.SaveToken = true;
                opt.TokenValidationParameters = new TokenValidationParameters()
                {
                    // Validation 
                    ValidateIssuer = true,
                    ValidIssuer = jwtSett.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtSett.Audience,
                    ValidateLifetime = true,
                    RequireExpirationTime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSett.SecurityKey)),
                    ClockSkew = TimeSpan.FromMinutes(5)

                };

            }); ;

            return Services;
        }
    }
}
