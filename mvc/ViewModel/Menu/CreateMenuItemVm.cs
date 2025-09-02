namespace RestaurangLunaMvc.ViewModel.Menu
{
    public class CreateMenuItemVM
    {
        public string MenuItem { get; set; }
        public double Price { get; set; }
        public string Description { get; set; }
        public bool IsPopular { get; set; }
        public string PictureUrl { get; set; }
    }
}
