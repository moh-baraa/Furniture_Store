using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Furniture_Store.Core.Models;

[Table("PRODUCT_MATERIALS")]
[Index("ProductId", "MaterialId", Name = "UQ_PRODUCT_MATERIAL", IsUnique = true)]
public partial class ProductMaterial
{
    [Key]
    [Column("ID")]
    [Precision(10)]
    public int Id { get; set; }

    [Column("PRODUCT_ID")]
    [Precision(10)]
    public int ProductId { get; set; }

    [Column("MATERIAL_ID")]
    [Precision(10)]
    public int MaterialId { get; set; }

    [ForeignKey("MaterialId")]
    [InverseProperty("ProductMaterials")]
    public virtual Material Material { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("ProductMaterials")]
    public virtual Product Product { get; set; } = null!;
}
