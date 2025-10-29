using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Task12th_OneToOneRelationship_UttamMishra.Models
{
    public class Passport
    {
        [Key]
        [ForeignKey("Person")]
        public int Personal { get; set; }

        [Required]
        [MaxLength(20)]
        public string PassportNumber { get; set; } = string.Empty;

        [Required]
        public DateTime IssueDate { get; set; }

        [Required]
        public DateTime ExpiryDate { get; set; }

        // Navigation property - One-to-One relationship
        public virtual Person Person { get; set; } = null!;
    }
}
