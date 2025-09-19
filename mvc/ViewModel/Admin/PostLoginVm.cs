using System.ComponentModel.DataAnnotations;

namespace RestaurangLunaMvc.ViewModel.Admin
{
    public class PostLoginVm
    {
        [Required(ErrorMessage = "Username is required")]
        [StringLength(35)]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Password is required")]
        [StringLength(35)]
        public string Password { get; set; }
    }
}
