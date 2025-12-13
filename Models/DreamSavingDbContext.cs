using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DreamSavingWeb.Models;

public partial class DreamSavingDbContext : DbContext
{
    public DreamSavingDbContext()
    {
    }

    public DreamSavingDbContext(DbContextOptions<DreamSavingDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Dream> Dreams { get; set; }

    public virtual DbSet<SavingRecord> SavingRecords { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAPTOP-G7143HD9\\SQLEXPRESS01;Database=DreamSavingDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Dream>(entity =>
        {
            entity.HasKey(e => e.DreamId).HasName("PK__Dreams__0AF2F90804AD3B11");

            entity.Property(e => e.DreamId).HasColumnName("DreamID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DreamName).HasMaxLength(100);
            entity.Property(e => e.Status).HasDefaultValue(0);
            entity.Property(e => e.TargetAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.Dreams)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Dreams__UserID__5165187F");
        });

        modelBuilder.Entity<SavingRecord>(entity =>
        {
            entity.HasKey(e => e.RecordId).HasName("PK__SavingRe__FBDF78C975367751");

            entity.Property(e => e.RecordId).HasColumnName("RecordID");
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DreamId).HasColumnName("DreamID");
            entity.Property(e => e.Note).HasMaxLength(200);
            entity.Property(e => e.SavedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Dream).WithMany(p => p.SavingRecords)
                .HasForeignKey(d => d.DreamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SavingRec__Dream__5535A963");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCACCE9F7B81");

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E46BFB050B").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Users__A9D105349DDCFA24").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.Username).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
