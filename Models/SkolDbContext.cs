using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Skoldatabas3.Models;

public partial class SkolDbContext : DbContext
{
    public SkolDbContext()
    {
    }

    public SkolDbContext(DbContextOptions<SkolDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Class> Classes { get; set; }

    public virtual DbSet<ClassMentor> ClassMentors { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Grade> Grades { get; set; }

    public virtual DbSet<GradeLevel> GradeLevels { get; set; }

    public virtual DbSet<Personal> Personals { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<Subject> Subjects { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=AHadi;Database=SKOL_DATABAS;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.ClassId).HasName("PK__Class__B0970537B68B7F08");

            entity.ToTable("Class");

            entity.Property(e => e.ClassId).HasColumnName("Class_Id");
            entity.Property(e => e.ClassName)
                .HasMaxLength(30)
                .HasColumnName("Class_Name");
        });

        modelBuilder.Entity<ClassMentor>(entity =>
        {
            entity.HasKey(e => e.ClassMentorId).HasName("PK__Class_Me__C6802C5DEBC926EC");

            entity.ToTable("Class_Mentor");

            entity.Property(e => e.ClassMentorId).HasColumnName("Class_Mentor_Id");
            entity.Property(e => e.ClassId).HasColumnName("Class_Id");
            entity.Property(e => e.PersonalId).HasColumnName("Personal_Id");

            entity.HasOne(d => d.Class).WithMany(p => p.ClassMentors)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Class_Men__Class__5070F446");

            entity.HasOne(d => d.Personal).WithMany(p => p.ClassMentors)
                .HasForeignKey(d => d.PersonalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Class_Men__Perso__5165187F");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DepartmentId).HasName("PK__Departme__151675F1A830C117");

            entity.Property(e => e.DepartmentId).HasColumnName("Department_Id");
            entity.Property(e => e.DepartmentName)
                .HasMaxLength(100)
                .HasColumnName("Department_Name");
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(e => e.GradeId).HasName("PK__Grade__D44371339E206B99");

            entity.ToTable("Grade");

            entity.Property(e => e.GradeId).HasColumnName("Grade_Id");
            entity.Property(e => e.GradeDate).HasColumnName("Grade_Date");
            entity.Property(e => e.GradeValue)
                .HasMaxLength(3)
                .HasColumnName("Grade_Value");
            entity.Property(e => e.StudentId).HasColumnName("Student_Id");
            entity.Property(e => e.SubjectId).HasColumnName("Subject_id");
            entity.Property(e => e.TeacherId).HasColumnName("Teacher_Id");

            entity.HasOne(d => d.Student).WithMany(p => p.Grades)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Grade__Student_I__59063A47");

            entity.HasOne(d => d.Subject).WithMany(p => p.Grades)
                .HasForeignKey(d => d.SubjectId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Grade__Subject_i__59FA5E80");

            entity.HasOne(d => d.Teacher).WithMany(p => p.Grades)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Grade__Teacher_I__5AEE82B9");
        });

        modelBuilder.Entity<GradeLevel>(entity =>
        {
            entity.HasKey(e => e.GradeLevelId).HasName("PK__Grade_Le__3873B3C2FE651E41");

            entity.ToTable("Grade_Level");

            entity.Property(e => e.GradeLevelId).HasColumnName("Grade_Level_Id");
            entity.Property(e => e.LevelName)
                .HasMaxLength(30)
                .HasColumnName("Level_Name");
            entity.Property(e => e.LevelNumber)
                .HasMaxLength(30)
                .HasColumnName("Level_Number");
        });

        modelBuilder.Entity<Personal>(entity =>
        {
            entity.HasKey(e => e.PersonalId).HasName("PK__Personal__732F9C0A43DB7EF8");

            entity.ToTable("Personal");

            entity.Property(e => e.PersonalId).HasColumnName("Personal_Id");
            entity.Property(e => e.DepartmentId).HasColumnName("Department_Id");
            entity.Property(e => e.FirstName).HasMaxLength(30);
            entity.Property(e => e.LastName).HasMaxLength(30);
            entity.Property(e => e.Position).HasMaxLength(30);
            entity.Property(e => e.Salary).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Department).WithMany(p => p.Personals)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("FK__Personal__Depart__5DCAEF64");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__Student__A2F4E98CFF327527");

            entity.ToTable("Student");

            entity.Property(e => e.StudentId).HasColumnName("Student_Id");
            entity.Property(e => e.ClassId).HasColumnName("Class_id");
            entity.Property(e => e.FirstName).HasMaxLength(30);
            entity.Property(e => e.LastName).HasMaxLength(30);
            entity.Property(e => e.SocialSecurity)
                .HasMaxLength(15)
                .HasColumnName("Social_Security");

            entity.HasOne(d => d.Class).WithMany(p => p.Students)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Student__Class_i__5441852A");
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.SubjectId).HasName("PK__Subjects__D98F54B6E89AEE43");

            entity.Property(e => e.SubjectId).HasColumnName("Subject_Id");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.SubjectName)
                .HasMaxLength(30)
                .HasColumnName("Subject_Name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
