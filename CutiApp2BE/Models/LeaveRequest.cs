using CutiApp2.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CutiApp2.Models
{
    public class LeaveRequest
    {
        [Key]
        public long Id { get; set; }

        [ForeignKey(nameof(User))]
        public long UserId { get; set; }
        public User? User { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        [MinLength(10)]
        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public EStatus Status { get; set; } = EStatus.Pending;
        public DateTime CreatedAt { get; set; }
    }
}
