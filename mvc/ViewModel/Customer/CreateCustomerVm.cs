namespace RestaurangLunaMvc.ViewModel.Customer
{
    public class CreateCustomerVm
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Notes { get; set; }
        public int NoShowCount { get; set; }
    }
}
