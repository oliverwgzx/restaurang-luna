namespace RestaurangLunaMvc.ViewModel.Booking
{
    public class BookingPageVm
    {
        public BookingBucket Bucket { get; set; }
        public List<GetBookingListVm> Bookings { get; set; } = new();
    }
}
