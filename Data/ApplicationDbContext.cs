using System;
using System.Collections.Generic;
using ASP260325.Models;
using Microsoft.EntityFrameworkCore;

namespace ASP260325.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Allatok> Allatoks { get; set; }

    public virtual DbSet<Gondozok> Gondozoks { get; set; }

    public virtual DbSet<Reszlegek> Reszlegeks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Allatok>(entity =>
        {
            entity.HasKey(e => e.AllatId).HasName("PK__Allatok__F2A6061E57D4002E");

            entity.HasOne(d => d.Gondozo).WithMany(p => p.Allatoks).HasConstraintName("FK_Allatok_Gondozok");

            entity.HasOne(d => d.Reszleg).WithMany(p => p.Allatoks).HasConstraintName("FK_Allatok_Reszlegek");
        });

        modelBuilder.Entity<Gondozok>(entity =>
        {
            entity.HasKey(e => e.GondozoId).HasName("PK__Gondozok__1D3A7D28737D582B");

            entity.Property(e => e.GondozoId).ValueGeneratedNever();
        });

        modelBuilder.Entity<Reszlegek>(entity =>
        {
            entity.HasKey(e => e.ReszlegId).HasName("PK__Reszlege__AA469D8EBD0C7421");

            entity.Property(e => e.ReszlegId).ValueGeneratedNever();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
