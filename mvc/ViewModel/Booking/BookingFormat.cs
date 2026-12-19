namespace RestaurangLunaMvc.ViewModel.Booking
{
    public static class BookingFormat
    {
        public static string StatusText(BookingStatus status) => status switch
        {
            BookingStatus.Confirmed => "Bekräftad",
            BookingStatus.CheckedIn => "Incheckad",
            BookingStatus.Completed => "Genomförd",
            BookingStatus.NoShow => "Utebliven",
            BookingStatus.Cancelled => "Avbokad",
            _ => status.ToString()
        };

        /// <summary>CSS modifier for the status text; the design system has no status colours.</summary>
        public static string StatusClass(BookingStatus status) => status switch
        {
            BookingStatus.Confirmed or BookingStatus.CheckedIn => "luna-status--active",
            BookingStatus.Cancelled => "luna-status--cancelled",
            _ => "luna-status--done"
        };

        /// <summary>For example "2026-12-12, 18:00–20:00".</summary>
        public static string TimeRange(DateTime start, DateTime end) =>
            $"{start:yyyy-MM-dd}, {start:HH:mm}–{end:HH:mm}";
    }
}
