using System.ComponentModel.DataAnnotations;

namespace WebApplication7.Models
{
    public class Registration
    {

        [Required(ErrorMessage ="Name is required ")]
        public required string name { get; set; }

        [Required(ErrorMessage="Password is required")]
        public required string password { get; set; }

        [Compare("password",ErrorMessage ="Password Not Matched")]
        public required string confirmPassword { get; set; }

        public required string role { get; set; } 

    }
}
