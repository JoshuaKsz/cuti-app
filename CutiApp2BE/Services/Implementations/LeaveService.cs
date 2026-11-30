using CutiApp2.DTOs.LeaveRequest;
using CutiApp2.Enums;
using CutiApp2.Exceptions;
using CutiApp2.Models;
using CutiApp2.Repositories;
using CutiApp2.Services.Interfaces;

namespace CutiApp2.Services.Implementations
{
    public class LeaveService : ILeaveService
    {
        private readonly IRepository<LeaveRequest> _leaveRequestRepository;
        private readonly IRepository<User> _userRepository;

        public LeaveService(IRepository<LeaveRequest> leaveRequest, IRepository<User> userRepository)
        {
            this._leaveRequestRepository = leaveRequest;
            this._userRepository = userRepository;
        }

        public async Task<LeaveRequest?> GetByIdAsync(long id)
        {
            return await this._leaveRequestRepository.GetByIdAsync(id);
        }

        public async Task<List<LeaveRequestResponse>> GetAllByUserId(long UserId)
        {
            List<LeaveRequest> leaveRequests = await this._leaveRequestRepository.GetAllAsync("User.UserId");

            return leaveRequests
                .Where(lr => lr.UserId == UserId)
                .Select(MapToResponse)
                .ToList();
        }


        public async Task<List<LeaveRequestResponse>> GetAllAsync()
        {
            List<LeaveRequest> leaveRequests = await this._leaveRequestRepository.GetAllAsync();
            return leaveRequests
                .Select(MapToResponse)
                .ToList();
        }



        //public async Task<List<ManagerApprovalResponse>> GetAllAsync()
        //{
        //    var leaveRequests = await this._leaveRequestRepository.GetAllAsync();

        //    var users = await this._userRepository.GetAllAsync();

        //    leaveRequests
        //        .Where(u => u.Id == users)

        //    return leaveRequests
        //        .Select(ToManagerApprovalResponse)
        //        .ToList();
        //    //return ToManagerApprovalResponse(leaveRequests);
        //}


        public async Task<LeaveRequestResponse?> CreateAsync(LeaveRequestRequest request, long userId)
        {
            // HArus ada validasi pengecekan dengan try catch dan transaksi



            await this._leaveRequestRepository.BeginTransactionAsync();


            // mini-proyek
            DateTime startDateUtc = request.StartDate != default
                ? request.StartDate.ToUniversalTime()
                : DateTime.UtcNow;
            DateTime endDateUtc = request.EndDate != default
                ? request.EndDate.ToUniversalTime()
                : DateTime.UtcNow;
            LeaveRequest leaveRequest = new LeaveRequest
            {
                UserId = userId,
                StartDate = startDateUtc,
                EndDate = endDateUtc,
                Reason = request.Reason,
                Status = EStatus.Pending,
                CreatedAt = DateTime.UtcNow
                //DateOnly.FromDayNumber
                //CreatedAt = request.EndDate
            };

            await this._leaveRequestRepository.AddAsync(leaveRequest);

            await this._leaveRequestRepository.SaveChangesAsync();
            await this._leaveRequestRepository.CommitTransactionAsync();


            LeaveRequest? created = await this.GetByIdAsync(leaveRequest.Id);
            return created != null ? MapToResponse(created) : null;
        }

        public async Task<bool> DeleteAsync(long id, long userId)
        {
            await this._leaveRequestRepository.BeginTransactionAsync();

            try
            {
                LeaveRequest? leaveRequest = await this._leaveRequestRepository.GetByIdAsync(id);
                if (leaveRequest == null)
                {
                    throw new NotFoundException("Data tidak ditemukan");
                }
                if (leaveRequest.UserId != userId)
                {
                    new UnauthorizedAccessException("Tidak memiliki izin");
                }

                if (leaveRequest.Status != EStatus.Pending)
                {
                    throw new StatusException(leaveRequest.Status);
                }

                this._leaveRequestRepository.Delete(leaveRequest);
                await this._leaveRequestRepository.SaveChangesAsync();
            }
            catch (UnauthorizedAccessException) { throw; }
            catch (StatusException) { throw; }
            catch (NotFoundException) { throw; }
            catch (Exception ex) { throw; }

            return true;

        }
        public async Task<LeaveRequestResponse?> UpdateStatusAsync(long id, EStatus newStatus)
        {
            var leaveRequest = await this._leaveRequestRepository.GetByIdAsync(id);
            if (leaveRequest == null) return null;
            await this._leaveRequestRepository.BeginTransactionAsync();
            try
            {
                if (leaveRequest.Status != EStatus.Pending)
                {
                    throw new StatusException(leaveRequest.Status);
                }

                leaveRequest.Status = newStatus;

                this._leaveRequestRepository.Update(leaveRequest);
                await this._leaveRequestRepository.SaveChangesAsync();

                var updated = await this._leaveRequestRepository.GetByIdAsync(id);
                return updated != null ? MapToResponse(updated) : null;
            }
            catch (StatusException)
            {
                throw;
            }
        }



        public ManagerApprovalResponse ToManagerApprovalResponse(LeaveRequest leaveRequest)
        {
            return new ManagerApprovalResponse
            {
                Id = leaveRequest.Id,
                UserId = leaveRequest.UserId,
                FullName = leaveRequest.User?.FullName ?? string.Empty,
                StartDate = leaveRequest.StartDate,
                EndDate = leaveRequest.EndDate,
                Reason = leaveRequest.Reason ?? string.Empty,
                Status = leaveRequest.Status,
                CreatedAt = leaveRequest.CreatedAt
            };
        }


        private static LeaveRequestResponse MapToResponse(LeaveRequest leaveRequest)
        {
            return new LeaveRequestResponse
            {
                Id = leaveRequest.Id,
                UserId = leaveRequest.UserId,
                StartDate = leaveRequest.StartDate,
                EndDate = leaveRequest.EndDate,
                Reason = leaveRequest.Reason,
                Status = leaveRequest.Status,
                CreatedAt = leaveRequest.CreatedAt
            };
        }
    }
}
