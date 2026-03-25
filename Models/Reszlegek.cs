using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASP260325.Models;

[Table("Reszlegek")]
public partial class Reszlegek
{
    [Key]
    [Column("reszleg_id")]
    public int ReszlegId { get; set; }

    [Column("nev")]
    [StringLength(100)]
    public string Nev { get; set; } = null!;

    [Column("meret_nm")]
    public int? MeretNm { get; set; }

    [InverseProperty("Reszleg")]
    public virtual ICollection<Allatok> Allatoks { get; set; } = new List<Allatok>();
}
