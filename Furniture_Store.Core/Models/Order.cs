using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Furniture_Store.Core.Models;

[Table("ORDERS")]
[Index("OrderNumber", Name = "UQ_ORDERS_NUMBER", IsUnique = true)]
public partial class Order
{
    [Key]
    [Column("ID")]
    [Precision(10)]
    public int Id { get; set; }

    [Column("ORDER_NUMBER")]
    [StringLength(30)]
    [Unicode(false)]
    public string OrderNumber { get; set; } = null!;

    [Column("PAYMENT_METHOD")]
    [StringLength(30)]
    [Unicode(false)]
    public string PaymentMethod { get; set; } = null!;

    [Column("STATUS")]
    [StringLength(30)]
    [Unicode(false)]
    public string Status { get; set; } = null!;

    [Column("TOTAL_AMOUNT", TypeName = "NUMBER(10,2)")]
    public decimal TotalAmount { get; set; }

    [Column("ORDER_CREATION")]
    [Precision(6)]
    public DateTime OrderCreation { get; set; }

    [Column("CUSTOMER_ID")]
    [Precision(10)]
    public int CustomerId { get; set; }

    [ForeignKey("CustomerId")]
    [InverseProperty("Orders")]
    public virtual Customer Customer { get; set; } = null!;

    [InverseProperty("Order")]
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
