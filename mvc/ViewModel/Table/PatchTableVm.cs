using System.ComponentModel.DataAnnotations;

namespace RestaurangLunaMvc.ViewModel.Table
{
    public class PatchTableVm
    {
        public int? TableId { get; set; }

        // Required although the API allows null: it skips empty values and would report success without saving.
        [Display(Name = "Bordsnummer")]
        [Required(ErrorMessage = "Ange ett bordsnummer i formatet T00.")]
        [RegularExpression("^T[0-9]{1,2}$", ErrorMessage = "Bordsnumret ska vara T följt av en eller två siffror, till exempel T7 eller T12.")]
        public string? TableNr { get; set; }

        [Display(Name = "Antal platser")]
        [Required(ErrorMessage = "Ange hur många gäster bordet rymmer.")]
        [Range(1, 8, ErrorMessage = "Antal platser måste vara mellan {1} och {2}.")]
        public int? Capacity { get; set; }
    }
}
