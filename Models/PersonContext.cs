using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CWeb.Models;

public partial class PersonContext : DbContext
{
    public PersonContext()
    {
    }

    public PersonContext(DbContextOptions<PersonContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Adress> Adresses { get; set; }

    public virtual DbSet<Fedstate> Fedstates { get; set; }

    public virtual DbSet<Person> People { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=10.50.118.35,1433;Database=person;User Id=rain;Password=MyStrongPassword123;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Adress>(entity =>
        {
            entity.ToTable("adress");

            entity.Property(e => e.AdressId).HasColumnName("adress_id");
            entity.Property(e => e.City)
                .HasMaxLength(50)
                .HasColumnName("city");
            entity.Property(e => e.FedId).HasColumnName("fed_id");
            entity.Property(e => e.No)
                .HasMaxLength(5)
                .IsFixedLength()
                .HasColumnName("no");
            entity.Property(e => e.Street)
                .HasMaxLength(50)
                .HasColumnName("street");
            entity.Property(e => e.Zip)
                .HasMaxLength(5)
                .HasColumnName("zip");

            //entity.HasOne(d => d.Fed).WithMany(p => p.Adresses)
            //    .HasForeignKey(d => d.FedId)
            //    .HasConstraintName("FK_adress_fedstate");
        });

        modelBuilder.Entity<Fedstate>(entity =>
        {
            entity.HasKey(e => e.FedId).HasName("PK__fedstate__5D2F7ABEC25E2E40");

            entity.ToTable("fedstate");

            entity.Property(e => e.FedId).HasColumnName("fed_id");
            entity.Property(e => e.FedName)
                .HasMaxLength(25)
                .HasColumnName("fed_name");
        });

        modelBuilder.Entity<Person>(entity =>
        {
            entity.ToTable("person");

            entity.Property(e => e.PersonId).HasColumnName("person_id");
            entity.Property(e => e.AdressId).HasColumnName("adress_id");
            entity.Property(e => e.Birthday)
                .HasColumnType("datetime")
                .HasColumnName("birthday");
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .HasColumnName("first_name");
            entity.Property(e => e.Gender)
                .HasMaxLength(1)
                .IsFixedLength()
                .HasColumnName("gender");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("last_name");

            //    entity.HasOne(d => d.Adress).WithMany(p => p.People)
            //        .HasForeignKey(d => d.AdressId)
            //        .HasConstraintName("FK_person_adress");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
