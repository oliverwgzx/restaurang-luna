using System.ComponentModel.DataAnnotations;

namespace RestaurangLunaMvc.ViewModel.Table
{
    public class PatchTableVm
    {
        public int? TableId { get; set; }

        [Display(Name = "Bordsnummer")]
        public string? TableNr { get; set; }

        [Display(Name = "Antal platser")]
        public int? Capacity { get; set; }
    }
}
