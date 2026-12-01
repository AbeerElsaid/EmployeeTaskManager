using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeTaskManager.ViewModels;

public class TaskListVM
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public DateTime Deadline { get; set; }
    public string? PdfFileName { get; set; }
}
