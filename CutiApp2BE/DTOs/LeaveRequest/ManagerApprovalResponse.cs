using CutiApp2.Enums;

namespace CutiApp2.DTOs.LeaveRequest
{
    public class ManagerApprovalResponse
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string FullName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; }
        public EStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
