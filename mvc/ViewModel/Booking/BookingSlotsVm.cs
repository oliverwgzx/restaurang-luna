namespace RestaurangLunaMvc.ViewModel.Booking
{
    public class BookingSlotsVm
    {
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public List<FreeTableVm> FreeTable { get; set; } = new();
    }
}
