using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace CampusFind.Models
{
    public enum ClaimStatus
    {
        Pending=1,
        Approved,
        Rejected,    
    }
    public class ItemClaim
    {
        public int ItemClaimId { get; set; }

        public int FoundItemId { get; set; }
        public int LostItemId { get; set; }

        [Required]
        public string ClaimantUserId { get; set; }

        [Required]
        public string ProofDescription { get; set; } 

        public string ProofImageUrl { get; set; }

        public ClaimStatus Status { get; set; } = ClaimStatus.Pending;

        public string AdminRemarks { get; set; } = String.Empty;

        public DateTime ClaimedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ResolvedAt { get; set; }

        [ForeignKey("FoundItemId")]
        public virtual FoundItem FoundItem { get; set; }

        [ForeignKey("LostItemId")]
        public virtual LostItem LostItem { get; set; }

        [ForeignKey("ClaimantUserId")]
        public virtual ApplicationUser ClaimantUser { get; set; }
    }
}