using RestaurangLunaMvc.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RestaurangLunaMvc.ViewModel.Booking
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum BookingStatus { Confirmed, CheckedIn, Completed, NoShow, Cancelled }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum BookingBucket
    {
        [Display(Name = "Tidigare")] Previous,
        [Display(Name = "Kommande")] Future,
        [Display(Name = "Alla")] All
    }
    public class GetBookingListVm
    {
        [Required(ErrorMessage = "Booking id is required")]
        public Guid BookingId { get; set; }
        public DateTime StartAt { get; set; }
        public int Duration { get; set; }
        public DateTime EndAt { get; set; }
        [Required(ErrorMessage = "Number of guest need to be between 1 and 8")]
        [Range(1, 8)]
        public int GuestAmount { get; set; }
        [JsonPropertyName("tableId_FK")]
        public int TableId { get; set; }
        public string? TableNr { get; set; }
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
