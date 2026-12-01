using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace EmployeeTaskManager.ViewModels;

public class TaskEditVM
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Task title is required.")]
    [MaxLength(150, ErrorMessage = "Title cannot exceed 150 characters.")]
    [Display(Name = "Task Title")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [MaxLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Deadline is required.")]
    [Display(Name = "Deadline")]
    public DateTime Deadline { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select an employee.")]
    [Display(Name = "Assign To Employee")]
    public int EmployeeId { get; set; }

    [Display(Name = "Replace PDF File (Optional)")]
    public IFormFile? PdfFile { get; set; }

    public string? ExistingPdfFileName { get; set; }

    // For Dropdown List
    public IEnumerable<SelectListItem>? Employees { get; set; }
}
