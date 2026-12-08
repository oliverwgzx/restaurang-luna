using System.ComponentModel.DataAnnotations;

namespace RestaurangLunaMvc.ViewModel.Table
{
    public class CreateTableVm
    {
        [Required(ErrorMessage = "Please enter a table nr with the format: T00")]
        public string TableNr { get; set; }
        [Required(ErrorMessage = "Table need a maximum capacity")]
        [Range(1, 8)]
        public int Capacity { get; set; }
    }
}
