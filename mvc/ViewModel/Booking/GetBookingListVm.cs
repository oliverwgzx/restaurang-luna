using RestaurangLunaMvc.Models;
using System.Text.Json.Serialization;

namespace RestaurangLunaMvc.ViewModel.Booking
{
    public enum BookingStatus { Confirmed, CheckedIn, Completed, NoShow, Cancelled }
    public enum BookingBucket { Previous, Current, Future, All }
    public class GetBookingListVm
    {
        public DateTimeOffset StartAt { get; set; }
        public int Duration { get; set; }
        public DateTimeOffset EndAt { get; set; }

        public int GuestAmount { get; set; }
        [JsonPropertyName("tableId_FK")]
        public int TableId { get; set; }
        public string? TableLabel { get; set; }
        [JsonPropertyName("customerId_FK")]
        public Guid? CustomerId { get; set; }

        public string SnapshotName { get; set; } = "";
        public string? SnapshotPhone { get; set; }
        public string? SnapshotEmail { get; set; }
        public string? SnapshotNotes { get; set; }

        public BookingStatus Status { get; set; }
        public BookingBucket Bucket { get; set; }
    }
}
