using System.ComponentModel.DataAnnotations;

namespace Application.Models
{
    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }=string.Empty;
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }= string.Empty;
        [Display(Name ="Remeber me?")]
        public bool RememberMe { get; set; }=false;
    }
}
