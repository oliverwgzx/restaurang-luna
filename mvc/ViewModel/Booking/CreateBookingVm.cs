using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RestaurangLunaMvc.ViewModel.Booking
{
    public class CreateBookingVm
    {
        public DateTimeOffset StartAt { get; set; }
        public int Duration { get; set; } = 120;
        [Range(1, 8, ErrorMessage = "Guests must be between 1 and 8")]
        public int GuestAmount { get; set; }
        [Required(ErrorMessage = "No table selected")]
        [JsonPropertyName("tableId_FK")]
        public int TableId { get; set; }
        public string? TableNr { get; set; }
        [JsonPropertyName("customerId_FK")]
        public Guid? CustomerId { get; set; }

        public string SnapshotName { get; set; }
        public string? SnapshotPhone { get; set; }
        public string? SnapshotEmail { get; set; }
        public string? SnapshotNotes { get; set; }

    }
}
