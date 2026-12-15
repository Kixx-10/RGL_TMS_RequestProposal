using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TMS_Proposal_Backend.Data;
using TMS_Proposal_Backend.DTOs;
using TMS_Proposal_Backend.DTOs.Common;
using TMS_Proposal_Backend.Models;
using TMS_Proposal_Backend.Models.Core;
using TMS_Proposal_Backend.Models.Master;
using TMS_Proposal_Backend.Repository.RequestRepository;
using TMS_Proposal_Backend.Services.AuditsLogService;

namespace TMS_Proposal_Backend.Services.RequestService
{
    public class GroupRequestService : IGroupRequestService
    {
        private readonly IMapper _mapper;
        private readonly IGroupRequestRepository _requestRepository;
        private readonly AppDbContext _context;
        private readonly ILogger<GroupRequestService> _logger;
        private readonly IAuditsLogService _auditsLogService;

        public GroupRequestService(
             IMapper mapper,
             IGroupRequestRepository requestRepository,
             AppDbContext context,
             ILogger<GroupRequestService> logger,
             IAuditsLogService auditsLogService
             )
        {
            _mapper = mapper;
            _requestRepository = requestRepository;
            _context = context;
            _logger = logger;
            _auditsLogService = auditsLogService;
        }

        public async Task<ServiceResponse<ResponseGroupRequestDTO>> CreateRequestAsync(CreateGroupRequestDTO dto, Guid createdByUserId)
        {
            try
            {
                var request = _mapper.Map<GroupRequestInformation>(dto);

                var createdRequest = await _requestRepository.CreateRequestAsync(request);

                await _auditsLogService.LogAsync(createdByUserId, "Request Created", new { createdRequest.GroupRequestId });

                var responseDto = _mapper.Map<ResponseGroupRequestDTO>(createdRequest);

                return ServiceResponse<ResponseGroupRequestDTO>.Success(responseDto, "Request Successfully created.");
            }
            //catch (Exception ex)
            //{
            //    _logger.LogError(ex, "Error creating request.");
            //    return ServiceResponse<ResponseGroupRequestDTO>.Failure("SERVER_ERROR", "Internal Server Error!");
            //}
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating request.");
                var actualError = ex.InnerException?.Message ?? ex.Message;
                return ServiceResponse<ResponseGroupRequestDTO>.Failure("SERVER_ERROR", actualError);
            }
        }

        public async Task<ServiceResponse<bool>> DeleteRequestAsync(Guid requestId, Guid deletedByUserId)
        {
            try
            {
                var isDeleted = await _requestRepository.DeleteRequestAsync(requestId);

                if (!isDeleted)
                {
                    return ServiceResponse<bool>.Failure("REQUEST_NOT_FOUND", "Request not found.");
                }

                await _auditsLogService.LogAsync(deletedByUserId, "Request Deleted", new { requestId });

                return ServiceResponse<bool>.Success(true, "Request deleted successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting request {RequestId}.", requestId);
                return ServiceResponse<bool>.Failure("SERVER_ERROR", "An internal server error occurred.");
            }
        }

        public async Task<ServiceResponse<IEnumerable<ResponseGroupRequestDTO>>> GetAllRequestsAsync(Guid userId, bool isAdmin)
        {
            try
            {
                var requests = await _requestRepository.GetAllRequestsAsync();

                var responseDto = _mapper.Map<IEnumerable<ResponseGroupRequestDTO>>(requests);

                return ServiceResponse<IEnumerable<ResponseGroupRequestDTO>>.Success(responseDto, "Requests retrieved successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all requests.");
                return ServiceResponse<IEnumerable<ResponseGroupRequestDTO>>.Failure("SERVER_ERROR", "Internal Server Error!");
            }
        }

        public async Task<ServiceResponse<ResponseGroupRequestDTO>> GetRequestByIdAsync(Guid requestId)
        {
            try
            {
                var request = await _requestRepository.GetRequestByIdAsync(requestId);

                if (request == null)
                {
                    return ServiceResponse<ResponseGroupRequestDTO>.Failure("REQUEST_NOT_FOUND", "Request not found.");
                }

                var responseDto = _mapper.Map<ResponseGroupRequestDTO>(request);

                return ServiceResponse<ResponseGroupRequestDTO>.Success(responseDto, "Request retrieved successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting request by ID.");
                return ServiceResponse<ResponseGroupRequestDTO>.Failure("SERVER_ERROR", "Internal Server Error!");
            }
        }

        public async Task<ServiceResponse<ResponseGroupRequestDTO>> UpdateRequestAsync(Guid requestId, UpdateGroupRequestDTO dto, Guid updatedByUserId)
        {
            try
            {
                var request = await _context.GroupRequestInformations
                    .Include(r => r.GroupRequestAttachments)
                    .FirstOrDefaultAsync(r => r.GroupRequestId == requestId);

                if (request is null)
                {
                    return ServiceResponse<ResponseGroupRequestDTO>.Failure("REQUEST_NOT_FOUND", "Request not found.");
                }

                if (dto.CustomerName is not null)
                {
                    request.CustomerName = dto.CustomerName;
                }

                // ၁. TransportationInfo ထပ်ထည့်ပါ
                if (dto.TransportationInfo is not null)
                {
                    request.TransportationInfo = dto.TransportationInfo;
                }

                // ၂. JobType ထပ်ထည့်ပါ
                if (dto.JobType is not null)
                {
                    request.JobType = dto.JobType;
                }

                if (dto.JobDate.HasValue)
                {
                    request.JobDate = dto.JobDate.Value;
                }

                request.UpdatedDate = DateTime.UtcNow;

                if (dto.Attachments is not null)
                {
                    var oldAttachments = request.GroupRequestAttachments.ToList();
                    _context.Set<RequestAttachment>().RemoveRange(oldAttachments);
                    request.GroupRequestAttachments.Clear();

                    var validAttachments = dto.Attachments
                        .Where(a => !string.IsNullOrWhiteSpace(a.FileUrl))
                        .ToList();

                    var newAttachments = _mapper.Map<List<RequestAttachment>>(validAttachments);

                    foreach (var attachment in newAttachments)
                    {
                        // ၃. RequestId အစား GroupRequestId ပြောင်းပါ
                        attachment.GroupRequestId = request.GroupRequestId;
                        request.GroupRequestAttachments.Add(attachment);
                    }

                    _context.Set<RequestAttachment>().AddRange(newAttachments);
                }

                var isUpdated = await _requestRepository.UpdateRequestAsync(request);

                if (!isUpdated)
                {
                    return ServiceResponse<ResponseGroupRequestDTO>.Failure("UPDATE_REQUEST_FAILED", "Failed to update request.");
                }

                await _auditsLogService.LogAsync(updatedByUserId, "Request Updated", new { request.GroupRequestId });

                var responseDto = _mapper.Map<ResponseGroupRequestDTO>(request);

                return ServiceResponse<ResponseGroupRequestDTO>.Success(responseDto, "Request updated successfully.");
            }
            catch (Exception ex)
            {
                var errorMsg = ex.InnerException?.Message ?? ex.Message;

                _logger.LogError(ex, "Error updating request {RequestId}: {Error}", requestId, errorMsg);

                return ServiceResponse<ResponseGroupRequestDTO>.Failure("SERVER_ERROR", $"Error: {errorMsg}");
            }
        }
    }
}
