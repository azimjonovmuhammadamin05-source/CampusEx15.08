using System;
using CampusCourseManager.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace CampusCourseManager.Migrations;

[DbContext(typeof(ApplicationDbContext))]
partial class ApplicationDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.10");

        modelBuilder.Entity("CampusCourseManager.Models.Course", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER").HasAnnotation("Sqlite:Autoincrement", true);
            b.Property<int>("Credits").HasColumnType("INTEGER");
            b.Property<string>("InstructorName").IsRequired().HasMaxLength(100).HasColumnType("TEXT");
            b.Property<string>("Title").IsRequired().HasMaxLength(150).HasColumnType("TEXT");
            b.HasKey("Id");
            b.HasIndex("Title").IsUnique();
            b.ToTable("Courses");
        });

        modelBuilder.Entity("CampusCourseManager.Models.Student", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER").HasAnnotation("Sqlite:Autoincrement", true);
            b.Property<string>("Email").IsRequired().HasMaxLength(150).HasColumnType("TEXT");
            b.Property<DateTime>("EnrollmentDate").HasColumnType("TEXT");
            b.Property<string>("FullName").IsRequired().HasMaxLength(100).HasColumnType("TEXT");
            b.HasKey("Id");
            b.HasIndex("Email").IsUnique();
            b.ToTable("Students");
        });

        modelBuilder.Entity("CampusCourseManager.Models.Enrollment", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER").HasAnnotation("Sqlite:Autoincrement", true);
            b.Property<int>("CourseId").HasColumnType("INTEGER");
            b.Property<DateTime>("EnrolledOn").HasColumnType("TEXT");
            b.Property<string>("Grade").HasColumnType("TEXT");
            b.Property<int>("StudentId").HasColumnType("INTEGER");
            b.HasKey("Id");
            b.HasIndex("CourseId");
            b.HasIndex("StudentId", "CourseId").IsUnique();
            b.ToTable("Enrollments");
        });

        modelBuilder.Entity("CampusCourseManager.Models.Enrollment", b =>
        {
            b.HasOne("CampusCourseManager.Models.Course", "Course").WithMany("Enrollments").HasForeignKey("CourseId").OnDelete(DeleteBehavior.Cascade).IsRequired();
            b.HasOne("CampusCourseManager.Models.Student", "Student").WithMany("Enrollments").HasForeignKey("StudentId").OnDelete(DeleteBehavior.Cascade).IsRequired();
            b.Navigation("Course");
            b.Navigation("Student");
        });
    }
}
