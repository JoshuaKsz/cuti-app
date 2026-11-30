using CutiApp2.Enums;

namespace CutiApp2.DTOs.Auth
{
    public class UserSummary
    {
        public long Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;

        public ERole Role { get; set; } = ERole.Employee;
    }
}
