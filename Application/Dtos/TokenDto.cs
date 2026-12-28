using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos
{
    public class TokenDto
    {
        public TokenDto(string id, string displayName, string email, string userName, IReadOnlyList<string>? roles = default)
        {
            Id = id;
            DisplayName = displayName;
            Email = email;
            UserName = userName;
            Roles = roles;
        }


        //id, displayname, email, username
        public string Id { get; set; } = default!;
        public string DisplayName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string UserName { get; set; } = default!;
        //roles
        public IReadOnlyList<string>? Roles { get; set; } = [];
    }
}
