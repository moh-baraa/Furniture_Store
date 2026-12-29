using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Furniture_Store.Core.Models;

[Table("COLORS")]
public partial class Color
{
    [Key]
    [Column("ID")]
    [Precision(10)]
    public int Id { get; set; }

    [Column("NAME")]
    [StringLength(100)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [Column("HASH_CODE")]
    [StringLength(20)]
    [Unicode(false)]
    public string HashCode { get; set; } = null!;

    [InverseProperty("Color")]
    public virtual ICollection<ProductColor> ProductColors { get; set; } = new List<ProductColor>();
}
