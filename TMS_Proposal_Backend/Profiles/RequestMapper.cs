using AutoMapper;
using TMS_Proposal_Backend.DTOs;
using TMS_Proposal_Backend.Models;
using TMS_Proposal_Backend.Models.Core;
using TMS_Proposal_Backend.Models.Master;

namespace TMS_Proposal_Backend.Profiles
{
    public class RequestMapper : Profile
    {
        public RequestMapper()
        {
   
            CreateMap<CreateRequestDTO, Request>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedByUserId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDated, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
              
                .ForMember(dest => dest.Trucks, opt => opt.MapFrom(src => src.Trucks))
                .ForMember(dest => dest.Attachments, opt => opt.MapFrom(src => src.Attachments));

        
            CreateMap<Request, ResponseRequestDTO>()
                .ForMember(dest => dest.Trucks, opt => opt.MapFrom(src => src.Trucks))
                .ForMember(dest => dest.Attachments, opt => opt.MapFrom(src => src.Attachments));

            // Truck Mappings
            CreateMap<CreateTruckDTO, Truck>()
                .ForMember(dest => dest.TruckId, opt => opt.Ignore())
                .ForMember(dest => dest.RequestId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDated, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore());

            CreateMap<Truck, ResponseTruckDTO>();

            //  Attachment Mappings
            CreateMap<CreateRequestAttachmentDTO, RequestAttachment>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.RequestId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
                .ForMember(dest => dest.GroupRequestId, opt => opt.Ignore());
            CreateMap<RequestAttachment, ResponseAttachmentDTO>();

            // 1. Create DTO -> Entity
            CreateMap<CreateGroupRequestDTO, GroupRequestInformation>()
                .ForMember(dest => dest.GroupRequestId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDated, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
                .ForMember(dest => dest.GroupRequestAttachments, opt => opt.MapFrom(src => src.Attachments));

            // 2. Entity -> Response DTO (Id နှင့် Attachments ကို ချိတ်ပေးခြင်း)
            CreateMap<GroupRequestInformation, ResponseGroupRequestDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.GroupRequestId))
                .ForMember(dest => dest.Attachments, opt => opt.MapFrom(src => src.GroupRequestAttachments));

            // 3. Create Attachment DTO -> Entity
            CreateMap<CreateGroupRequestAttachmentDTO, RequestAttachment>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.RequestId, opt => opt.Ignore())
                .ForMember(dest => dest.GroupRequestId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore());

            // 4. Entity -> Response Group Attachment DTO   
            CreateMap<RequestAttachment, ResponseGroupAttachmentDTO>();

            CreateMap<UpdateGroupAttachmentDTO, RequestAttachment>()
                    .ForMember(dest => dest.Id, opt => opt.Ignore())
                    .ForMember(dest => dest.RequestId, opt => opt.Ignore())
                    .ForMember(dest => dest.GroupRequestId, opt => opt.Ignore())
                    .ForMember(dest => dest.CreatedDate, opt => opt.Ignore());

        }
    }
}