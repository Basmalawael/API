using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Contracts
{
    public interface IIdentityService
    {
        Task<Result<IdentityAuthentication>> FindUserByEmailAsync(string email, CancellationToken ct = default);
        Task<Result<bool>> CheckPasswordAsync(string email, string password, CancellationToken ct = default);
        Task<Result<IReadOnlyList<string>>> GetuserRole(string email, CancellationToken ct = default);
        Task<Result<IdentityAuthentication>> CreateUserAsync(RegisterDto registerDto, CancellationToken ct = default);
    }
}
