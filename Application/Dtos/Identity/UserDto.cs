using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace Application.Dtos.Identity
{
    public class UserDto
    {
        public string Email { get; set; } = default!;
        public string DisplayName { get; set; } = default!;
        public string Token { get; set; } = default!;
    }
}
