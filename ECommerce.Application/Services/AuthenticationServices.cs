using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Identity;
using ECommerce.Application.Specification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Services
{
    public class AuthenticationServices : IAuthenticationService
    {
        private readonly IIdentityService _identityService;
        private readonly ITokenService _tokenService;

        public AuthenticationServices( IIdentityService identityService , ITokenService tokenService)
        {
            _identityService = identityService;
            _tokenService = tokenService;
        }


        public async Task<Result<UserDto>> LoginAsync(Login loginDto, CancellationToken ct = default)
        {
            // check Email :

            var userResult = await _identityService.FindUserByEmailAsync(loginDto.Email);

            if (!userResult.IsSuccess)
                return Result<UserDto>.Fail(userResult.Erorrs);

            // check Password :

            var userPassword = await _identityService.CheckPasswordAsync( loginDto.Email, loginDto.Password);

            if (!userPassword.data)   // لو داتا غلط 
                return Result<UserDto>.Fail(Error.Unauthorized("InValid Email or Password"));


            var user = userResult.data;
            var RolesResult = await _identityService.GetuserRole(user.Email);
            var roles = RolesResult.data;


            var LoignUser = new UserDto()
            {
                Email = loginDto.Email,
                DisplayName = user.DisplayName,
                Token = _tokenService.CreateToken(user.Id , user.Email , user.UserName , roles)
            };

            return Result<UserDto>.Ok(LoignUser);

        }

        public async Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto, CancellationToken ct = default)
        {
            var userResult = await _identityService.CreateUserAsync(registerDto , ct );
            
            if (!userResult.IsSuccess)
            {
                return Result<UserDto>.Fail(userResult.Erorrs);
            }

            var user = userResult.data;
            var RolesResult = await _identityService.GetuserRole(user.Email);
            var roles = RolesResult.data;

            return Result<UserDto>.Ok(new UserDto()
            {
                DisplayName =userResult.data.DisplayName ,
                Email = userResult.data.Email,
                Token = _tokenService.CreateToken(user.Id, user.Email, user.UserName, roles)
            });

        }
    }
}
