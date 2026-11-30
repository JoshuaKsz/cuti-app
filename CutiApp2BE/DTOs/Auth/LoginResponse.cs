using CutiApp2.Enums;

namespace CutiApp2.DTOs.Auth
{
    public class LoginResponse
    {
        public string Status { get; set; } = "success";
        public string Token { get; set; } = string.Empty;


        public UserSummary User { get; set; } = new();
    }
}
