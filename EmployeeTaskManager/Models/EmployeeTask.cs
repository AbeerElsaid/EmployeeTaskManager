namespace EmployeeTaskManager.Models;

public class EmployeeTask
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Deadline { get; set; }
    public string? PdfFileName { get; set; }

    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
}