using System.ComponentModel.DataAnnotations;

namespace RestaurangLunaMvc.ViewModel.Booking
{
    public class BookingPageVm
    {
        public BookingBucket Bucket { get; set; }
        [Required(ErrorMessage = "Could not retrive booking list")]
        public List<GetBookingListVm> Bookings { get; set; } = new();
    }
}
