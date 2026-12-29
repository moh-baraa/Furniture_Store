using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Furniture_Store.Core.Models;

[Table("CUSTOMERS")]
public partial class Customer
{
    [Key]
    [Column("ID")]
    [Precision(10)]
    public int Id { get; set; }

    [Column("FULL_NAME")]
    [StringLength(100)]
    [Unicode(false)]
    public string FullName { get; set; } = null!;

    [Column("PHONE_NUMBER")]
    [StringLength(20)]
    [Unicode(false)]
    public string PhoneNumber { get; set; } = null!;

    [Column("DELIVERY_ADDRESS")]
    [StringLength(200)]
    [Unicode(false)]
    public string DeliveryAddress { get; set; } = null!;

    [InverseProperty("Customer")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
