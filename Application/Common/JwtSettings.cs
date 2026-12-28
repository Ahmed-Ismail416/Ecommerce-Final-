using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common
{
    public class JwtSettings
    {
       

        // Define properties for JWT settings
        public string Key { get; set; } = default!;
        public string Issuer { get; set; } = default!;
        public string Audience { get; set; } = default!;
        public int DurationInDays { get; set; } = default!;
    }
}
