using CutiApp2.DTOs.LeaveRequest;
using CutiApp2.Enums;
using CutiApp2.Models;

namespace CutiApp2.Services.Interfaces
{
    public interface ILeaveService
    {
        Task<LeaveRequest?> GetByIdAsync(long id);

        Task<List<LeaveRequestResponse>> GetAllByUserId(long userId);

        Task<LeaveRequestResponse?> CreateAsync(LeaveRequestRequest request, long userId);

        Task<List<LeaveRequestResponse>> GetAllAsync();

        Task<LeaveRequestResponse?> UpdateStatusAsync(long id, EStatus newStatus);

        Task<bool> DeleteAsync(long id, long userId);
    }
}
