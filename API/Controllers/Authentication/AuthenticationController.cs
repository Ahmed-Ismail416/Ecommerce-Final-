using Application.Contracts.Authientication;
using Application.Dtos;
using Application.Dtos.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.Controllers.Authentication
{
    public class AuthenticationController : ApiBaseController
    {
        private readonly IAuthenticationService authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService)
        {
            this.authenticationService = authenticationService;
        }
        [HttpPost("login")]
        public async Task<ActionResult<UserDto>> LoginAsync(LoginDto loginDto,CancellationToken ct)
        {
            var result = await authenticationService.LoginAsync(loginDto, ct);
            return ToActionResult(result);
        }
        [HttpPost("register")]
        public async Task<ActionResult<UserDto>> RegisterAsync(RegisterDto registerDto, CancellationToken ct)
        =>  ToActionResult(await authenticationService.RegisterAsync(registerDto, ct));

        [HttpGet("emailexists")]
        public async Task<ActionResult<bool>> CheckEmail([FromQuery]string email,CancellationToken ct)
        {
            return ToActionResult(await authenticationService.CheckEmailExistAsync(email, ct));
        }

        [HttpGet("currentuser")]
        [Authorize]
        public async Task<ActionResult<UserDto>> GetCurrentUserAsync(CancellationToken ct)
        {
            var email = GetEmailFromToken(HttpContext);
            return ToActionResult(await authenticationService.GetCurrentUserAsync(email));
        }

        [HttpGet("address")]
        [Authorize]
        public async Task<ActionResult<AddressDto>> GetUserAddressAsync(CancellationToken ct)
        {
            var email = GetEmailFromToken(HttpContext);
            return ToActionResult(await authenticationService.GetUserAddress(email, ct));
        }


        [HttpPost("updateaddress")]
        [Authorize]
        public async Task<ActionResult<AddressDto>> UpdateUserAddressAsync([FromBody] AddressDto addressDto, CancellationToken ct)
        {
            var email = GetEmailFromToken(HttpContext);
            return ToActionResult(await authenticationService.UpSertUserAddressAsync(email, addressDto, ct));
        }

    }
}
