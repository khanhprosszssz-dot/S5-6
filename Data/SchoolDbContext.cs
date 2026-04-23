using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Example.Models.Domain;

namespace Example.Data
{
    public partial class SchoolDbContext : DbContext
    {
        public SchoolDbContext()
        {
        }

        public SchoolDbContext(DbContextOptions<SchoolDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>(entity =>
            {
                entity.ToTable("Student");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Name)
                    .HasMaxLength(100);

                entity.Property(e => e.Birth)
                    .HasColumnType("datetime");

                entity.Property(e => e.Gender);

                entity.Property(e => e.ImgUrl)
                    .HasMaxLength(255);

                entity.Property(e => e.Mssv)
                    .HasMaxLength(50);

                entity.Property(e => e.Description)
                    .HasMaxLength(255);
            });
        }
    }
}