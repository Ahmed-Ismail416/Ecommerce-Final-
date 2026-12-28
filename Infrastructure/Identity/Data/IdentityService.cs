using Application.Common;
using Application.Contracts;
using Application.Dtos;
using Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Identity.Data
{
    public class IdentityService : IIdentityService
    {
        private readonly UserManager<ApplicationUser> userManager;

        public IdentityService(UserManager<ApplicationUser> userManager)
        {
            this.userManager = userManager;
        }

        public async Task<Result<bool>> CheckEmailExistAsync(string email, CancellationToken ct = default)
        {
            return await userManager.FindByEmailAsync(email) is not null;
        }

        public async Task<Result<bool>> CheckPasswordAsync(string email, string password, CancellationToken ct)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
                return Result<bool>.Fail(Error.NotFound("User.NotFound", $"User not found with email {email}"));
            else
                return await userManager.CheckPasswordAsync(user, password);
        }

        public async Task<Result<IdentityUserResult>> CreateUserAsync(RegisterDto registerDto, CancellationToken ct)
        {
            //create User 
            var user = new ApplicationUser
            {
                DisplayName = registerDto.DisplayName,
                Email = registerDto.Email,
                UserName = registerDto.UserName
            };
            var result = await userManager.CreateAsync(user, registerDto.Password);
            if (!result.Succeeded)
            {
                return Result<IdentityUserResult>.Fail(Error.BadRequest("User.Create", $"Failed to create user: {string.Join(", ", result.Errors.Select(e => e.Description))}"));
            }
            return new IdentityUserResult(user.Id, user.DisplayName, user.Email!, user.UserName!);
        }

        public async Task<Result<IdentityUserResult>> FindUserByEmailAsync(string email, CancellationToken ct)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return Result<IdentityUserResult>.Fail(Error.NotFound("User", "User not found"));
            }
            return new IdentityUserResult(user.Id, user.DisplayName, user.Email!, user.UserName!);
        }

        public async Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(string userId, CancellationToken ct = default)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return Result<IReadOnlyList<string>>.Fail(Error.NotFound("User.NotFound", $"User not found with id {userId}"));
            }

            var roles = await userManager.GetRolesAsync(user);
            return Result<IReadOnlyList<string>>.Ok(roles.ToList());
        }

        public async Task<Result<AddressDto>> InsertOrUpdateUserAddressAsync(string email, AddressDto addressDto, CancellationToken ct = default)
        {
            var user =  await userManager.Users.Include(u => u.Addresse).FirstOrDefaultAsync(u => u.Email == email);
             if(user?.Addresse == null)
            {
                //insert
                user!.Addresse = new Address()
                {
                    FirstName = addressDto.FirstName,
                    LastName = addressDto.LastName,
                    City = addressDto.City,
                    Street = addressDto.Street,
                    Country = addressDto.Country
                };
            }
            else
            {
                user.Addresse.FirstName = addressDto.FirstName;
                user.Addresse.LastName = addressDto.LastName;
                user.Addresse.City = addressDto.City;
                user.Addresse.Country = addressDto.Country;
                user.Addresse.Street = addressDto.Street;

            }
            var result = await userManager.UpdateAsync(user);
            if(!result.Succeeded)
            {
                return Result<AddressDto>.Fail(Error.InternalServerError("Address.UpdateFailed", string.Join(", ", result.Errors.Select(e => e.Description))    ));
            }
            return Result<AddressDto>.Ok(addressDto);
        }

        async Task<Result<AddressDto>> IIdentityService.GetUserAddressByEmailAsync(string email, CancellationToken ct)
        {
            var user =await  userManager.Users.Include(u => u.Addresse).FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                return Result<AddressDto>.Fail(Error.NotFound("User.NotFound", $"User not found with email {email}"));
            }
            if (user.Addresse == null)
            {
                return Result<AddressDto>.Fail(Error.NotFound("Address.NotFound", $"Address not found for user with email {email}"));
            }
            return Result<AddressDto>.Ok(new AddressDto
            {
                FirstName = user.Addresse.FirstName,
                LastName = user.Addresse.LastName,
                Street = user.Addresse.Street,
                City = user.Addresse.City,
                Country = user.Addresse.Country
            });
        }

      
    }
}
