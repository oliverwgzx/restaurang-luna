using System.ComponentModel.DataAnnotations;

namespace RestaurangLunaMvc.ViewModel.Menu
{
    public class DeleteMenuItemVm
    {
        [Required(ErrorMessage = "Menu item not found")]
        public int MenuId { get; set; }
    }
}
