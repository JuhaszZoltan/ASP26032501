using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ASP260325.Models;

[Table("Allatok")]
public partial class Allatok
{
    [Key]
    [Column("allat_id")]
    public int AllatId { get; set; }

    [Column("nev")]
    [StringLength(50)]
    public string? Nev { get; set; }

    [Column("faj")]
    [StringLength(50)]
    public string Faj { get; set; } = null!;

    [Column("eletkor")]
    public double Eletkor { get; set; }

    [Column("reszleg_id")]
    [JsonIgnore]
    [ValidateNever]
    public int? ReszlegId { get; set; }

    [Column("gondozo_id")]
    [JsonIgnore]
    [ValidateNever]
    public int? GondozoId { get; set; }

    [ForeignKey("GondozoId")]
    [InverseProperty("Allatoks")]
    [JsonIgnore]
    [ValidateNever]
    public virtual Gondozok? Gondozo { get; set; }

    [ForeignKey("ReszlegId")]
    [InverseProperty("Allatoks")]
    [JsonIgnore]
    [ValidateNever]
    public virtual Reszlegek? Reszleg { get; set; }
}
