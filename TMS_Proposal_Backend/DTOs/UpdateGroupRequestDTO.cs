namespace TMS_Proposal_Backend.DTOs
{
    public class UpdateGroupRequestDTO
    {
        public string? CustomerName { get; set; }
        public string? TransportationInfo { get; set; }
        public string? JobType { get; set; }
        public DateTime? JobDate { get; set; }
        public List<UpdateGroupAttachmentDTO>? Attachments { get; set; }
    }

    
    public class UpdateGroupAttachmentDTO
    {
        public string FileName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
    }
}