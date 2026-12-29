using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Furniture_Store.Core.Models;

[Table("ADMIN_NOTIFICATIONS")]
public partial class AdminNotification
{
    [Key]
    [Column("ID")]
    [Precision(10)]
    public int Id { get; set; }

    [Column("MESSAGE_TYPE")]
    [StringLength(20)]
    [Unicode(false)]
    public string MessageType { get; set; } = null!;

    [Column("MESSAGE_TEXT")]
    [StringLength(500)]
    [Unicode(false)]
    public string MessageText { get; set; } = null!;

    [Required]
    [Column("IS_READ", TypeName = "NUMBER(1)")]
    public bool? IsRead { get; set; }

    [Column("CREATED_AT")]
    [Precision(6)]
    public DateTime CreatedAt { get; set; }
}
