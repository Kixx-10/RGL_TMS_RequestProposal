using TMS_Proposal_Backend.Models.Core;

namespace TMS_Proposal_Backend.Repository.RequestRepository
{
    public interface IGroupRequestRepository
    {
        Task<GroupRequestInformation> CreateRequestAsync(GroupRequestInformation request);

        Task<IEnumerable<GroupRequestInformation>> GetAllRequestsAsync();

        Task<GroupRequestInformation?> GetRequestByIdAsync(Guid id);

        Task<bool> UpdateRequestAsync(GroupRequestInformation request);
        Task<bool> DeleteRequestAsync(Guid requestId);
    }
}
