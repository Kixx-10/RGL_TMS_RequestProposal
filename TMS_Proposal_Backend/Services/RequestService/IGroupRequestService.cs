using TMS_Proposal_Backend.DTOs;
using TMS_Proposal_Backend.DTOs.Common;

namespace TMS_Proposal_Backend.Services.RequestService
{
    public interface IGroupRequestService
    {
        // Create
        Task<ServiceResponse<ResponseGroupRequestDTO>> CreateRequestAsync(CreateGroupRequestDTO dto,Guid createdByUserId);

        // Read all requests
        Task<ServiceResponse<IEnumerable<ResponseGroupRequestDTO>>> GetAllRequestsAsync(Guid userId, bool isAdmin);

        // Read request by ID
        Task<ServiceResponse<ResponseGroupRequestDTO>> GetRequestByIdAsync(Guid requestId);

        Task<ServiceResponse<ResponseGroupRequestDTO>> UpdateRequestAsync(Guid requestId, UpdateGroupRequestDTO dto, Guid updatedByUserId);
        Task<ServiceResponse<bool>> DeleteRequestAsync(Guid requestId, Guid deletedByUserId);
    }
}
