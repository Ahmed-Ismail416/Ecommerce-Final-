using Application.Common;
using Application.Dtos;
using Application.Dtos.Identity;

namespace Application.Contracts
{
    public interface IIdentityService
    {
        Task<Result<IdentityUserResult>> FindUserByEmailAsync(string email, CancellationToken ct);
        Task<Result<bool>> CheckPasswordAsync(string email, string password, CancellationToken ct);
        Task<Result<IdentityUserResult>> CreateUserAsync(RegisterDto identityUser, CancellationToken ct);
        Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(string userId, CancellationToken ct = default);
        Task<Result<bool>> CheckEmailExistAsync(string email, CancellationToken ct = default);
        Task<Result<AddressDto>> GetUserAddressByEmailAsync(string email, CancellationToken ct = default);
        Task<Result<AddressDto>> InsertOrUpdateUserAddressAsync(string email, AddressDto addressDto, CancellationToken ct = default);
    }
}
