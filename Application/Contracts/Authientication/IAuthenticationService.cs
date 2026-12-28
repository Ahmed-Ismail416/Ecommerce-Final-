using Application.Common;
using Application.Dtos;
using Application.Dtos.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Contracts.Authientication
{
    public interface IAuthenticationService
    {
        Task<Result<UserDto>> LoginAsync(LoginDto login, CancellationToken ct = default);
        Task<Result<UserDto>> RegisterAsync(RegisterDto registor, CancellationToken ct = default);
        Task<Result<bool>> CheckEmailExistAsync(string email, CancellationToken ct);
        Task<Result<UserDto>> GetCurrentUserAsync(string email, CancellationToken ct = default);
        Task<Result<AddressDto>> GetUserAddress(string email, CancellationToken ct = default);
        Task<Result<AddressDto>> UpSertUserAddressAsync(string email, AddressDto addressDto, CancellationToken ct = default);
    }
}
