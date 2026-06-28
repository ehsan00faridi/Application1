using System.ComponentModel.DataAnnotations;

namespace Application.Models
{
    public class RegisterDto
    {
        [Required]
        public string Email { get; set; } = string.Empty;
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        [Display(Name ="Confirm password")]
        [Compare("Password",ErrorMessage = "The Password and Confirm password do not match")]
       public string Confirmpassword {  get; set; }=string.Empty;

    }
}
