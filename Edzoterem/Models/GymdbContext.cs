using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Edzoterem.Models;

public partial class GymdbContext : DbContext
{
    public GymdbContext()
    {
    }

    public GymdbContext(DbContextOptions<GymdbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Member> Members { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("members");

            entity.Property(e => e.BirthYear).HasColumnType("int(11)");
            entity.Property(e => e.City).HasMaxLength(40);
            entity.Property(e => e.Email).HasMaxLength(60);
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.RegTime)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("datetime");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
