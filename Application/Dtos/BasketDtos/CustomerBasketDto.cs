using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos.BasketDtos
{
    public class BasketDto
    {
        public string Id { get; set; } = default!;
        public ICollection<BasketItemDto> Items { get; set; } = new List<BasketItemDto>();
    }
}
