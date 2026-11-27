using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace API.Model;

public partial class ApiAndroidContext : DbContext
{
    public ApiAndroidContext()
    {
    }

    public ApiAndroidContext(DbContextOptions<ApiAndroidContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Product__3214EC07A4A7803A");

            entity.ToTable("Product");

            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
