namespace TMS_Proposal_Backend.DTOs
{
    public class CreateGroupRequestDTO
    {
        public string CustomerName { get; set; } = string.Empty;
        public DateTime JobDate { get; set; } = DateTime.UtcNow;

        public string TransportationInfo { get; set; } = string.Empty;
        public string JobType { get; set; } = string.Empty;
        public List<CreateGroupRequestAttachmentDTO> Attachments { get; set; } = new();
        
    }
    public class CreateGroupRequestAttachmentDTO
    {
        public string FileName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
    }

}
