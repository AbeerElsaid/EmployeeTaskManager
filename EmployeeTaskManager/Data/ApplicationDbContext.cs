using EmployeeTaskManager.Models;
using Microsoft.EntityFrameworkCore;
namespace EmployeeTaskManager.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {}

    public DbSet<Employee> Employees { get; set; }
    public DbSet<EmployeeTask> EmployeeTasks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name)
                  .IsRequired()
                  .HasMaxLength(100);
            entity.Property(e => e.Department)
                  .IsRequired()
                  .HasMaxLength(50);
            entity.HasData(
                    new Employee { Id = 1, Name = "Ahmed Mahmoud", Department = "Backend" },
                    new Employee { Id = 2, Name = "Sara Khaled", Department = "Frontend" },
                    new Employee { Id = 3, Name = "Omar Tarek", Department = "UI/UX" },
                    new Employee { Id = 4, Name = "Nourhan Ali", Department = "Testing" },
                    new Employee { Id = 5, Name = "Youssef Adel", Department = "DevOps" },
                    new Employee { Id = 6, Name = "Mariam Hassan", Department = "Mobile" }
            );
        });

        modelBuilder.Entity<EmployeeTask>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Title)
                  .IsRequired()
                  .HasMaxLength(150);
            entity.Property(t => t.Description)
                  .IsRequired()
                  .HasMaxLength(1000);
            entity.Property(t => t.Deadline)
                  .IsRequired();
            entity.Property(t => t.PdfFileName)
                  .IsRequired(false)
                  .HasMaxLength(255);
            entity.HasOne(t => t.Employee)
                  .WithMany(e => e.Tasks)
                  .HasForeignKey(t => t.EmployeeId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

    }
}
