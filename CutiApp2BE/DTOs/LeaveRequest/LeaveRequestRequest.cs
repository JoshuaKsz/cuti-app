using CutiApp2.Enums;
using CutiApp2.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CutiApp2.DTOs.LeaveRequest
{
    public class LeaveRequestRequest
    {
        [Required(ErrorMessage = "StartDate wajib diisi")]
        public DateTime StartDate { get; set; }
        [Required(ErrorMessage = "EndDate wajib diisi")]
        public DateTime EndDate { get; set; }
        [Required(ErrorMessage = "Harus memiliki Alasan")]
        [MinLength(10, ErrorMessage = "Alasan tidak boleh kurang dari 10 karakter")]
        [MaxLength(500, ErrorMessage = "Alasan tidak boleh melebih dari 500 karakter")]
        public string Reason { get; set; } = string.Empty;
    }
}
