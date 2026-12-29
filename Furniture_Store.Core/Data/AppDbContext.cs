using System;
using System.Collections.Generic;
using Furniture_Store.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Furniture_Store.Core.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Admin> Admins { get; set; }

    public virtual DbSet<AdminNotification> AdminNotifications { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Color> Colors { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Material> Materials { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderItem> OrderItems { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductColor> ProductColors { get; set; }

    public virtual DbSet<ProductImage> ProductImages { get; set; }

    public virtual DbSet<ProductMaterial> ProductMaterials { get; set; }

    public virtual DbSet<Room> Rooms { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseOracle("Name=DBConnectionString");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasDefaultSchema("FURNITURE_STORE")
            .UseCollation("USING_NLS_COMP");

        modelBuilder.Entity<Admin>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSTIMESTAMP ");
        });

        modelBuilder.Entity<AdminNotification>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSTIMESTAMP ");
            entity.Property(e => e.IsRead).HasDefaultValueSql("0 ");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.Property(e => e.OrderCreation).HasDefaultValueSql("SYSTIMESTAMP ");

            entity.HasOne(d => d.Customer).WithMany(p => p.Orders).HasConstraintName("FK_ORDERS_CUSTOMERS");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasOne(d => d.Order).WithMany(p => p.OrderItems).HasConstraintName("FK_ORDER_ITEMS_ORDERS");

            entity.HasOne(d => d.Product).WithMany(p => p.OrderItems)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ORDER_ITEMS_PRODUCT");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSTIMESTAMP ");
            entity.Property(e => e.Quantity).HasDefaultValueSql("0 ");

            entity.HasOne(d => d.Category).WithMany(p => p.Products).HasConstraintName("FK_PRODUCTS_CATEGORY");

            entity.HasOne(d => d.Room).WithMany(p => p.Products).HasConstraintName("FK_PRODUCTS_ROOM");
        });

        modelBuilder.Entity<ProductColor>(entity =>
        {
            entity.HasOne(d => d.Color).WithMany(p => p.ProductColors).HasConstraintName("FK_PC_COLOR");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductColors).HasConstraintName("FK_PC_PRODUCT");
        });

        modelBuilder.Entity<ProductImage>(entity =>
        {
            entity.Property(e => e.IsMain).HasDefaultValueSql("0 ");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductImages)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRODUCT_IMAGES_PRODUCT");
        });

        modelBuilder.Entity<ProductMaterial>(entity =>
        {
            entity.HasOne(d => d.Material).WithMany(p => p.ProductMaterials).HasConstraintName("FK_PM_MATERIAL");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductMaterials).HasConstraintName("FK_PM_PRODUCT");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
