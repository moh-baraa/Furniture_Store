using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Furniture_Store.Core.Models;

[Table("PRODUCTS")]
public partial class Product
{
    [Key]
    [Column("ID")]
    [Precision(10)]
    public int Id { get; set; }

    [Column("NAME")]
    [StringLength(150)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [Column("DESCRIPTION")]
    [StringLength(1000)]
    [Unicode(false)]
    public string? Description { get; set; }

    [Column("PRICE", TypeName = "NUMBER(10,2)")]
    public decimal Price { get; set; }

    [Column("WIDTH_MM")]
    [Precision(10)]
    public int? WidthMm { get; set; }

    [Column("HEIGHT_MM")]
    [Precision(10)]
    public int? HeightMm { get; set; }

    [Column("DEPTH_MM")]
    [Precision(10)]
    public int? DepthMm { get; set; }

    [Column("WARRANTY_MONTHS")]
    [Precision(5)]
    public short? WarrantyMonths { get; set; }

    [Column("QUANTITY")]
    [Precision(10)]
    public int Quantity { get; set; }

    [Column("CREATED_AT")]
    [Precision(6)]
    public DateTime CreatedAt { get; set; }

    [Column("CATEGORY_ID")]
    [Precision(10)]
    public int? CategoryId { get; set; }

    [Column("ROOM_ID")]
    [Precision(10)]
    public int? RoomId { get; set; }

    [ForeignKey("CategoryId")]
    [InverseProperty("Products")]
    public virtual Category? Category { get; set; }

    [InverseProperty("Product")]
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    [InverseProperty("Product")]
    public virtual ICollection<ProductColor> ProductColors { get; set; } = new List<ProductColor>();

    [InverseProperty("Product")]
    public virtual ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();

    [InverseProperty("Product")]
    public virtual ICollection<ProductMaterial> ProductMaterials { get; set; } = new List<ProductMaterial>();

    [ForeignKey("RoomId")]
    [InverseProperty("Products")]
    public virtual Room? Room { get; set; }
}
