using System.ComponentModel.DataAnnotations;

namespace TMS_Proposal_Backend.Models.Core
{
    public class GroupRequestInformation
    {
        [Key]
        public Guid GroupRequestId { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        public string TransportationInfo { get; set; } = string.Empty;

        [Required]
        public DateTime JobDate { get; set; } = DateTime.UtcNow;

        [Required]
        [MaxLength(20)]
        public string JobType { get; set; } = string.Empty;

        [Required]
        public DateTime CreatedDated { get; set; } = DateTime.UtcNow.Date;
        public DateTime? UpdatedDate { get; set; }
        public virtual ICollection<RequestAttachment> GroupRequestAttachments { get; set; } = new List<RequestAttachment>();
    }
}
