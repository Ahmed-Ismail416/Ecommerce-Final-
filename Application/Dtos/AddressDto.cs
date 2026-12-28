using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.Dtos
{
    public class AddressDto
    {
        //city , street, counytry , firstname, last name ; all required
        [Required]
        public string FirstName { get; set; } = default!;
        [Required]
        public string LastName { get; set; } = default!;
        [Required]
        public string Street { get; set; } = default!;
        [Required]
        public string City { get; set; } = default!;
        [Required]
        public string Country { get; set; } = default!;
    }
}
