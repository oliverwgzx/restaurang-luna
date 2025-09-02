using System.Text.Json.Serialization;

namespace RestaurangLunaMvc.ViewModel.Booking
{
    public class CreateBookingVm
    {
        public DateTimeOffset StartAt { get; set; }
        public int Duration { get; set; } = 120;
        public int GuestAmount { get; set; }
        [JsonPropertyName("tableId_FK")]
        public int TableId { get; set; }
        public string? TableLabel { get; set; }
        [JsonPropertyName("customerId_FK")]
        public Guid? CustomerId { get; set; }

        public string SnapshotName { get; set; }
        public string? SnapshotPhone { get; set; }
        public string? SnapshotEmail { get; set; }
        public string? SnapshotNotes { get; set; }

    }
}
