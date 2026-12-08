using System.ComponentModel.DataAnnotations;

namespace RestaurangLunaMvc.ViewModel.Menu
{
    public class MenuItemPicVm
    {
        public string MenuItem { get; set; }
        public string Description { get; set; }
        [Url]
        public string PictureUrl { get; set; }
    }
}
