using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Identity;
using ECommerce.Infrastructure.Entity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Services
{
    public class IdentityService : IIdentityService
    {
        private readonly UserManager<ApplicationUser> userManager;

        public IdentityService(UserManager<ApplicationUser> userManager)
        {
            this.userManager = userManager;
        }

        public async Task<Result<bool>> CheckPasswordAsync(string email, string password, CancellationToken ct = default)
        {
            var user = await userManager.FindByEmailAsync(email);

            if (user == null)

                return Result<bool>.Fail(Error.NotFound(" Not Found Error", "User Not Found "));
            else

                return Result<bool>.Ok(await userManager.CheckPasswordAsync(user , password));
        }

        public async Task<Result<IdentityAuthentication>> CreateUserAsync(RegisterDto registerDto, CancellationToken ct = default)
        {

            // 1 Application User 
            // 2 UserManager 


            var user = new ApplicationUser()
            {
                Email = registerDto.Email,
                DisplayName = registerDto.DisplayName,
                PhoneNumber = registerDto.PhoneNumber,
                UserName = registerDto.UserName
            };
            var result = await userManager.CreateAsync(user, registerDto.Password);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(E => new Error(E.Code, E.Description)).ToList();

                return Result<IdentityAuthentication>.Fail(errors);
            }

            return Result<IdentityAuthentication>.Ok(new IdentityAuthentication(user.Id , user.DisplayName , user.Email , user.UserName));
        }

        public async Task<Result<IdentityAuthentication>> FindUserByEmailAsync(string email, CancellationToken ct = default)
        {
            var user = await userManager.FindByEmailAsync(email);

            if (user == null)
                return Result<IdentityAuthentication>.Fail(Error.NotFound(" Not Found Error", "User Not Found "));

            else
                return Result<IdentityAuthentication>.Ok
                                                  ( new IdentityAuthentication(  user.Id, user.DisplayName, user.Email, user.UserName));

        }

        public async Task<Result<IReadOnlyList<string>>> GetuserRole(string email, CancellationToken ct = default)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (email == null)
                return Result<IReadOnlyList<string>>.Fail(Error.NotFound("Not Found" , "User Not Found"));

            var roles = await userManager.GetRolesAsync(user);

            return Result<IReadOnlyList<string>>.Ok(roles.ToList());
        }
    }
}
