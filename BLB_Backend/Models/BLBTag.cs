using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BLB_Backend.Models
{
    [Table("tblBLBTags")]
    public class BLBTag
    {
        [Key]
        public long ID { get; set; }

        [Required]
        [MaxLength(16)]
        public string TagUID { get; set; } = string.Empty;

        [MaxLength(6)]
        public string? TagKeyA { get; set; }

        [MaxLength(6)]
        public string? TagKeyB { get; set; }

        [MaxLength(3)]
        public string? TagAccessBits { get; set; }

        [MaxLength(1)]
        public string? TagGenPurposeByte { get; set; }

        [MaxLength(16)]
        public string? TagType { get; set; }

        [MaxLength(16)]
        public string? ObjectID { get; set; }

        public int? ObjectTypeID { get; set; }

        public int? CollectionID { get; set; }

        [MaxLength(80)]
        public string? OwnerName { get; set; }

        [MaxLength(80)]
        public string? SourceName { get; set; }

        public string? Message { get; set; }

        public DateTimeOffset? CreateTimeStamp { get; set; }

        [MaxLength(30)]
        public string? CreatedBy { get; set; }

        [MaxLength(15)]
        public string? Status { get; set; }

        public DateTimeOffset? LastModifiedTimeStamp { get; set; }

        [MaxLength(30)]
        public string? LastModifiedBy { get; set; }

        public int? AccountID { get; set; }

        public int? CustomerID { get; set; }

        public int? LibraryID { get; set; }

        public int? ClassroomID { get; set; }
    }
}
