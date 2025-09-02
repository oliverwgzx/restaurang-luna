using System.Text.Json.Serialization;

namespace RestaurangLunaMvc.ViewModel.Booking
{
    public class GetAvailableBookingsVm
    {
        [JsonPropertyName("date")]
        public string Date { get; set; } = "";
        public int Guests { get; set; }
        public List<BookingSlotsVm> slots { get; set; } = new();
    }
}
