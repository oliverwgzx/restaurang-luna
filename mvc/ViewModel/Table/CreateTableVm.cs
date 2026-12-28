using System.ComponentModel.DataAnnotations;

namespace RestaurangLunaMvc.ViewModel.Table
{
    public class CreateTableVm
    {
        [Display(Name = "Bordsnummer")]
        [Required(ErrorMessage = "Ange ett bordsnummer i formatet T00.")]
        public string TableNr { get; set; }

        [Display(Name = "Antal platser")]
        [Required(ErrorMessage = "Ange hur många gäster bordet rymmer.")]
        [Range(1, 8, ErrorMessage = "Antal platser måste vara mellan {1} och {2}.")]
        public int Capacity { get; set; }
    }
}
