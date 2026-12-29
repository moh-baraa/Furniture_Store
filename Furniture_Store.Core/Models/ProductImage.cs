using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Furniture_Store.Core.Models;

[Table("PRODUCT_IMAGES")]
public partial class ProductImage
{
    [Key]
    [Column("ID")]
    [Precision(10)]
    public int Id { get; set; }

    [Column("IMAGE_URL")]
    [StringLength(500)]
    [Unicode(false)]
    public string ImageUrl { get; set; } = null!;

    [Required]
    [Column("IS_MAIN", TypeName = "NUMBER(1)")]
    public bool? IsMain { get; set; }

    [Column("PRODUCT_ID")]
    [Precision(10)]
    public int ProductId { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("ProductImages")]
    public virtual Product Product { get; set; } = null!;
}
