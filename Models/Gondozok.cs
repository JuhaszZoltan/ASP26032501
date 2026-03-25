using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASP260325.Models;

[Table("Gondozok")]
public partial class Gondozok
{
    [Key]
    [Column("gondozo_id")]
    public int GondozoId { get; set; }

    [Column("nev")]
    [StringLength(100)]
    public string Nev { get; set; } = null!;

    [Column("szakterulet")]
    [StringLength(100)]
    public string? Szakterulet { get; set; }

    [InverseProperty("Gondozo")]
    public virtual ICollection<Allatok> Allatoks { get; set; } = new List<Allatok>();
}
