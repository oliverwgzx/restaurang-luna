using System.ComponentModel.DataAnnotations;

namespace RestaurangLunaMvc.ViewModel.Menu
{
    public class GetMenuListVm
    {
        public int MenuId { get; set; }
        public string MenuItem { get; set; }
        public double Price { get; set; }
        public string Description { get; set; }
        public bool IsPopular { get; set; }
        public string PictureUrl { get; set; }
    }
}
