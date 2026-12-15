namespace TMS_Proposal_Backend.DTOs
{
    public class ResponseGroupRequestDTO
    {
        public Guid Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string TransportationInfo { get; set; } = string.Empty;
        public DateTime JobDate { get; set; } = DateTime.UtcNow.Date;
        public string JobType { get; set; } = string.Empty;
        public List<ResponseGroupAttachmentDTO> Attachments { get; set; } = new();
    }
    public class ResponseGroupAttachmentDTO
    {
        public Guid Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
    }
}
