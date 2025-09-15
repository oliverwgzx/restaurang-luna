using System.Text.Json.Serialization;

namespace RestaurangLunaMvc.ViewModel.Booking
{

    public class PatchBookingVm
    {
        public Guid BookingId { get; set; }
        public DateTimeOffset? StartAt { get; set; }
        public int? Duration { get; set; }
        public int? GuestAmount { get; set; }
        [JsonPropertyName("tableId_FK")]
        public int? TableId { get; set; }
        [JsonPropertyName("customerId_FK")]
        public Guid? CustomerId { get; set; }

        public BookingStatus? Status { get; set; }
    }
}
