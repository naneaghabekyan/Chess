using System.ComponentModel.DataAnnotations;

namespace Chess.Domain.Requests
{
    public class RegisterRequest
    {
        [Required(ErrorMessage = "Nickname is required")]
        [StringLength(30, ErrorMessage = "The nickname must not exceed 30 characters")]
        public string Nickname { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [MinLength(8, ErrorMessage = "The password must be at least 8 characters")]
        public string Password { get; set; }
    }
}
