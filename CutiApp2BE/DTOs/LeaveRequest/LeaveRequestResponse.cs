using CutiApp2.Enums;
using CutiApp2.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CutiApp2.DTOs.LeaveRequest
{
    public class LeaveRequestResponse
    {
        public long Id { get; set; }

        public long UserId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Reason { get; set; }
        public EStatus Status { get; set; } 
        public DateTime CreatedAt { get; set; }
            
    }
}
