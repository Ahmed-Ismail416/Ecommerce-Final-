using System.ComponentModel.DataAnnotations;

namespace Application.Dtos.BasketDtos
{
    public class BasketItemDto
    {
        [Required(ErrorMessage = "Id is required")]
        public int Id { get; set; } = default!;
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;
        [Range(1, double.MaxValue, ErrorMessage = "Price must be greater than 0")   ]
        public decimal Price { get; set; } = default!;
        [Range(1, 50, ErrorMessage = "Quantity must be between 1 and 50")]
        public int Quantity { get; set; } = default!;
    }
}