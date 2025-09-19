using System.ComponentModel.DataAnnotations;

namespace RestaurangLunaMvc.ViewModel.Booking
{
    public class DeleteBookingVm
    {
        [Required(ErrorMessage = "No booking found")]
        public Guid BookingId { get; set; }
    }
}
