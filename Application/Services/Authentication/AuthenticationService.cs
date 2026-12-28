using Application.Common;
using Application.Contracts;
using Application.Contracts.Authientication;
using Application.Dtos;
using Application.Dtos.Identity;

namespace Application.Services.Authentication
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IIdentityService identityService;
        private readonly ITokenService tokenService;

        public AuthenticationService(IIdentityService identityService, ITokenService tokenService)
        {
            this.identityService = identityService;
            this.tokenService = tokenService;
        }

        public async Task<Result<bool>> CheckEmailExistAsync(string email, CancellationToken ct)
         => await identityService.CheckEmailExistAsync(email);

        public async Task<Result<UserDto>> GetCurrentUserAsync(string email, CancellationToken ct = default)
        {
            var userResult = await identityService.FindUserByEmailAsync(email, ct);
            if (!userResult.IsSuccess)
            {
                return Result<UserDto>.Fail(userResult.Errors);
            }
            var user = userResult.data;
            var rolesResult = await identityService.GetUserRolesAsync(user.Id, ct);
            var token = tokenService.GenerateJwtToken(user.Id, user.DisplayName, user.Email, user.UserName, rolesResult.data);
            return new UserDto()
            {
                DisplayName = user.DisplayName,
                Email = user.Email,
                Token = token
            };
        }

        public async Task<Result<AddressDto>> GetUserAddress(string email, CancellationToken ct = default)
        {
            return await identityService.GetUserAddressByEmailAsync(email, ct);
        }

        public async Task<Result<UserDto>> LoginAsync(LoginDto login, CancellationToken ct = default)
        {
            //find user by email
            var user = await identityService.FindUserByEmailAsync(login.Email, ct);
            if (user.IsSuccess == false)
            {
                return Result<UserDto>.Fail(user.Errors);
            }
            //check password
            var isPasswordValid = await identityService.CheckPasswordAsync(login.Email, login.Password, ct);
            if (isPasswordValid.IsSuccess == false)
            {
                return Result<UserDto>.Fail(isPasswordValid.Errors);
            }
            if (!isPasswordValid.data)
            {
                return Result<UserDto>.Fail(Error.Unauthorized("User not found"));
            }
            //generate token
            var roles = await identityService.GetUserRolesAsync(user.data.Id, ct);
            var tokenResult = tokenService.GenerateJwtToken(user.data.Id, user.data.DisplayName, user.data.Email, user.data.UserName, roles.data );

            //return result
            return new UserDto
            {
                Email = user.data.Email,
                DisplayName = user.data.DisplayName,
                Token = tokenResult
            };


        }

        public async Task<Result<UserDto>> RegisterAsync(RegisterDto registor, CancellationToken ct = default)
        {

            //create user
            var createdUser = await identityService.CreateUserAsync(registor, ct);
            if (!createdUser.IsSuccess)
            {
                return Result<UserDto>.Fail(createdUser.Errors);
            }

            var tokenResult = tokenService.GenerateJwtToken(createdUser.data.Id, createdUser.data.DisplayName, createdUser.data.Email, createdUser.data.UserName, null);
            //return result
            return new UserDto
            {
                Email = createdUser.data.Email,
                Token = tokenResult,
                DisplayName = createdUser.data.DisplayName
            };
        }

        public async Task<Result<AddressDto>> UpSertUserAddressAsync(string email, AddressDto addressDto, CancellationToken ct = default)
        {
            return await  identityService.InsertOrUpdateUserAddressAsync(email, addressDto, ct);
        }
    }
}
