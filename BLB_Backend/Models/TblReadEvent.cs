using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net;
using System.Collections;

[Table("tblReadEvents")]
public class TblReadEvent
{
    [Key]
    public long REventID { get; set; }

    public DateTime REventDateTime { get; set; }

    public int? LibraryID { get; set; }

    public bool Successful { get; set; }

    public int? App { get; set; }
    public int? AppMode { get; set; }

    public IPAddress? NodeAddress { get; set; }

    [StringLength(60)]
    public string? NodeArchitecture { get; set; }

    public BitArray[]? TagUID { get; set; }

    [StringLength(30)]
    public string? NodeOS { get; set; }

    [StringLength(16)]
    public string? ObjectID { get; set; }
}
