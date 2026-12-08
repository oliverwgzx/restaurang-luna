using System.ComponentModel.DataAnnotations;

namespace RestaurangLunaMvc.ViewModel.Table
{
    public class DeleteTableVm
    {
        [Required(ErrorMessage = "Table could not be deleted")]
        public int TableId { get; set; }
    }
}
