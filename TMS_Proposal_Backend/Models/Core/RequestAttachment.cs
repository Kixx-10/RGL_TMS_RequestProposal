using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TMS_Proposal_Backend.Models.Core;

namespace TMS_Proposal_Backend.Models
{
    public class RequestAttachment
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid? GroupRequestId { get; set; }
        [ForeignKey("GroupRequestId")]
        public GroupRequestInformation? GroupRequests { get; set; }

        public Guid? RequestId { get; set; }

        [ForeignKey("RequestId")]
        public Request? Request { get; set; }

        [Required]
        [MaxLength(255)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string FileUrl { get; set; } = string.Empty; // Server တွင် သိမ်မည့် GUID  Path

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}