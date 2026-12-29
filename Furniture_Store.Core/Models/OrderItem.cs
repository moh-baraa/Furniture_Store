using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Furniture_Store.Core.Models;

[Table("ORDER_ITEMS")]
public partial class OrderItem
{
    [Key]
    [Column("ID")]
    [Precision(10)]
    public int Id { get; set; }

    [Column("QUANTITY")]
    [Precision(10)]
    public int Quantity { get; set; }

    [Column("UNIT_PRICE", TypeName = "NUMBER(10,2)")]
    public decimal UnitPrice { get; set; }

    [Column("ORDER_ID")]
    [Precision(10)]
    public int OrderId { get; set; }

    [Column("PRODUCT_ID")]
    [Precision(10)]
    public int ProductId { get; set; }

    [ForeignKey("OrderId")]
    [InverseProperty("OrderItems")]
    public virtual Order Order { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("OrderItems")]
    public virtual Product Product { get; set; } = null!;
}
