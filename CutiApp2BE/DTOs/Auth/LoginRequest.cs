using System.ComponentModel.DataAnnotations;

namespace CutiApp2.DTOs.Auth
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Username wajib diisi.")]
        [MaxLength(50, ErrorMessage = "Username terlalu panjang.")]
        public string Username { get; set; } = string.Empty;

        [MaxLength(100, ErrorMessage = "Password terlalu panjang.")]
        public string Password { get; set; } = string.Empty;
    }
}
