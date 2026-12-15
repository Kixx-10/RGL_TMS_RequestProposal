using Microsoft.EntityFrameworkCore;
using TMS_Proposal_Backend.Data;
using TMS_Proposal_Backend.Models.Core;

namespace TMS_Proposal_Backend.Repository.RequestRepository
{
   
    public class GroupRequestRepository : IGroupRequestRepository
    {
        private readonly AppDbContext _context;
        public GroupRequestRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<GroupRequestInformation> CreateRequestAsync(GroupRequestInformation request)
        {
            _context.GroupRequestInformations.Add(request);
            await _context.SaveChangesAsync();

            return request;
        }

        public async Task<bool> DeleteRequestAsync(Guid requestId)
        {
            var request = await _context.GroupRequestInformations
                .Include(r => r.GroupRequestAttachments)
                .FirstOrDefaultAsync(r => r.GroupRequestId == requestId);

            if (request is null)
            {
                return false;
            }

            _context.GroupRequestInformations.Remove(request);

            var result = await _context.SaveChangesAsync();

            return result > 0;
        }

        public async Task<IEnumerable<GroupRequestInformation>> GetAllRequestsAsync()
        {
            return await _context.GroupRequestInformations
                .Include(r => r.GroupRequestAttachments)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<GroupRequestInformation?> GetRequestByIdAsync(Guid id)
        {
            return await _context.GroupRequestInformations
                .Include(r => r.GroupRequestAttachments)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.GroupRequestId == id);
        }

        public async Task<bool> UpdateRequestAsync(GroupRequestInformation request)
        {
            var result = await _context.SaveChangesAsync();

            return result > 0;
        }
    }
}
