using System.ComponentModel.DataAnnotations;

namespace RestaurangLunaMvc.ViewModel.Menu
{
    public class CreateMenuItemVM
    {
        [Required(ErrorMessage = "Item name is required")]
        [StringLength(30)]
        public string MenuItem { get; set; }
        [Required(ErrorMessage = "Price is required")]
        [Range(10, 1000)]
        public double Price { get; set; }
        [Required(ErrorMessage = "Please enter ingridents/description for dish")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Please select if dish is popular or not")]
        public bool IsPopular { get; set; }
        [Required(ErrorMessage = "Please enter a valid picture URL")]
        [Url]
        public string PictureUrl { get; set; }
    }
}
