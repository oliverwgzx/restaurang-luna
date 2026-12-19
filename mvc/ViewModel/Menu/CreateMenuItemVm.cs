using System.ComponentModel.DataAnnotations;

namespace RestaurangLunaMvc.ViewModel.Menu
{
    public class CreateMenuItemVM
    {
        [Display(Name = "Namn")]
        [Required(ErrorMessage = "Ange rättens namn.")]
        [StringLength(30, ErrorMessage = "Namnet får vara högst {1} tecken.")]
        public string MenuItem { get; set; }

        [Display(Name = "Pris (kr)")]
        [Required(ErrorMessage = "Ange ett pris.")]
        [Range(10, 1000, ErrorMessage = "Priset måste vara mellan {1} och {2} kr.")]
        public double? Price { get; set; }

        [Display(Name = "Beskrivning")]
        [Required(ErrorMessage = "Beskriv rätten, t.ex. ingredienser.")]
        public string Description { get; set; }

        [Display(Name = "Populär rätt")]
        public bool IsPopular { get; set; }

        [Display(Name = "Bild-URL")]
        [Required(ErrorMessage = "Ange en länk till en bild.")]
        [Url(ErrorMessage = "Ange en giltig länk som börjar med https://.")]
        public string PictureUrl { get; set; }
    }
}
