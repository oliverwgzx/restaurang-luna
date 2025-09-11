//namespace RestaurangLunaMvc.Models
//{
//    public enum BookingStatus { Confirmed, CheckedIn, Completed, NoShow, Cancelled }
//    public enum BookingBucket { Previous, Current, Future, All }    
//    public class Booking
//    {
//        public Guid BookingId { get; set; }

//        public DateTimeOffset StartAt { get; set; }
//        public int Duration { get; set; }
//        public DateTimeOffset EndAt { get; set; }

//        public int GuestAmount { get; set; }

//        public int TableId { get; set; }
//        public string? TableLabel { get; set; }

//        public Guid? CustomerId { get; set; }

//        public string SnapshotName { get; set; } = "";
//        public string? SnapshotPhone { get; set; }
//        public string? SnapshotEmail { get; set; }
//        public string? SnapshotNotes { get; set; }

//        public BookingStatus Status { get; set; }

//        public DateTimeOffset? CheckedInAt { get; set; }
//        public DateTimeOffset? CompletedAt { get; set; }
//        public DateTimeOffset? CancelledAt { get; set; }

//        public DateTimeOffset CreatedAt { get; set; }
//        public DateTimeOffset? UpdatedAt { get; set; }
//    }
//}
