using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("tblObjects")]
public class TblObject
{
    [Key]
    [StringLength(16)]
    public string ObjectID { get; set; } = null!;

    public int? CollectionID { get; set; }
    public int? ObjectTypeID { get; set; }
    public int? LibraryID { get; set; }

    [StringLength(255)]
    public string? ObjectName { get; set; }

    [StringLength(255)]
    public string? ObjectDescription { get; set; }

    [StringLength(30)]
    public string? PrimaryCharacter1 { get; set; }

    [StringLength(30)]
    public string? PrimaryCharacter2 { get; set; }

    public string? PrimaryTheme { get; set; }

    [StringLength(30)]
    public string? SecondaryTheme { get; set; }

    [StringLength(30)]
    public string? TertiaryTheme { get; set; }

    [StringLength(30)]
    public string? RelatedAnimal { get; set; }

    public int? VersionID { get; set; }
    public DateTime? VersionDate { get; set; }

    [StringLength(15)]
    public string? Status { get; set; }

    public DateTime? CreateTimeStamp { get; set; }

    [StringLength(30)]
    public string? CreatedBy { get; set; }

    public DateTime? LastModifiedTimeStamp { get; set; }

    [StringLength(30)]
    public string? LastModifiedBy { get; set; }
}
