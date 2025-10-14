using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LUserMVC.Models
{
    public class LoginUser
    {
        [Key]
        public int UserId { get; set; }

        [Required(ErrorMessage = "User Name is required")]
        [StringLength(50, ErrorMessage = "User Name cannot exceed 50 characters")]
        public required string UserName { get; set; }

        [Required(ErrorMessage = "Mobile number is required")]
        [Range(0000000000, 9999999999, ErrorMessage = "Enter a valid 10-digit mobile number")]
        public long Mobile { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [StringLength(50)]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(250, ErrorMessage = "Address cannot exceed 250 characters")]
        public required string Address { get; set; }

        [Required(ErrorMessage = "Date is required")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [NotMapped]
        public  string? Password { get; set; }
    }
}
