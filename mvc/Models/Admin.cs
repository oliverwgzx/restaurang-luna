using System.ComponentModel.DataAnnotations;

namespace RestaurangLunaMvc.Models
{
    public class Admin
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string PasswordHash { get; set; }
    }
}
