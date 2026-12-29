using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Furniture_Store.Core.Models;

[Table("PRODUCT_COLORS")]
[Index("ProductId", "ColorId", Name = "UQ_PRODUCT_COLOR", IsUnique = true)]
public partial class ProductColor
{
    [Key]
    [Column("ID")]
    [Precision(10)]
    public int Id { get; set; }

    [Column("COLOR_ID")]
    [Precision(10)]
    public int ColorId { get; set; }

    [Column("PRODUCT_ID")]
    [Precision(10)]
    public int ProductId { get; set; }

    [ForeignKey("ColorId")]
    [InverseProperty("ProductColors")]
    public virtual Color Color { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("ProductColors")]
    public virtual Product Product { get; set; } = null!;
}
