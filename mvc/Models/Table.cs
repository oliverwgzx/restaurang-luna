using System.ComponentModel.DataAnnotations;

namespace RestaurangLunaMvc.Models
{
    public class Table
    {
        public int TableId { get; set; }
        public string TableNr { get; set; } = "";
        public int Capacity { get; set; }

    }
}
