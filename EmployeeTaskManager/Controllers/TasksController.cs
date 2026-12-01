using EmployeeTaskManager.Data;
using EmployeeTaskManager.Models;
using EmployeeTaskManager.Services;
using EmployeeTaskManager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTaskManager.Controllers;
public class TasksController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IFileService _fileService;

    // Inject both DbContext and IFileService via Constructor
    public TasksController(ApplicationDbContext context, IFileService fileService)
    {
        _context = context;
        _fileService = fileService;
    }

    // GET: /Tasks/Index (Read all tasks)
    public async Task<IActionResult> Index()
    {
        var tasks = await _context.EmployeeTasks
            .AsNoTracking()
            .OrderBy(t => t.Deadline)
            .Select(t => new TaskListVM
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                EmployeeName = t.Employee!.Name,
                Department = t.Employee.Department,
                Deadline = t.Deadline,
                PdfFileName = t.PdfFileName
            })
            .ToListAsync();

        return View(tasks);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var viewModel = new TaskCreateVM
        {
            Employees = await _context.Employees
                .AsNoTracking()
                .Select(e => new SelectListItem
                {
                    Value = e.Id.ToString(),
                    Text = $"{e.Name} ({e.Department})"
                })
                .ToListAsync()
        };

        return View(viewModel);
    }

    // 2. CREATE (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TaskCreateVM model)
    {
        // Check PDF extension if a file was uploaded
        if (model.PdfFile != null && Path.GetExtension(model.PdfFile.FileName).ToLower() != ".pdf")
        {
            ModelState.AddModelError(nameof(model.PdfFile), "Only PDF files are allowed.");
        }

        if (!ModelState.IsValid)
        {
            model.Employees = await _context.Employees
                .AsNoTracking()
                .Select(e => new SelectListItem
                {
                    Value = e.Id.ToString(),
                    Text = $"{e.Name} ({e.Department})"
                })
                .ToListAsync();

            return View(model);
        }

        var task = new EmployeeTask
        {
            Title = model.Title,
            Description = model.Description,
            Deadline = model.Deadline,
            EmployeeId = model.EmployeeId,
            PdfFileName = await _fileService.UploadFileAsync(model.PdfFile, "pdfs")
        };

        _context.EmployeeTasks.Add(task);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Task has been created successfully!";
        return RedirectToAction(nameof(Index));
    }

    // 3. EDIT (GET)
    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var task = await _context.EmployeeTasks.FindAsync(id);
        if (task == null) return NotFound();

        var viewModel = new TaskEditVM
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Deadline = task.Deadline,
            EmployeeId = task.EmployeeId,
            ExistingPdfFileName = task.PdfFileName,
            Employees = await _context.Employees
                .AsNoTracking()
                .Select(e => new SelectListItem
                {
                    Value = e.Id.ToString(),
                    Text = $"{e.Name} ({e.Department})"
                })
                .ToListAsync()
        };

        return View(viewModel);
    }

    // 3. EDIT (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TaskEditVM model)
    {
        if (model.PdfFile != null && Path.GetExtension(model.PdfFile.FileName).ToLower() != ".pdf")
        {
            ModelState.AddModelError(nameof(model.PdfFile), "Only PDF files are allowed.");
        }

        if (!ModelState.IsValid)
        {
            model.Employees = await _context.Employees
                .AsNoTracking()
                .Select(e => new SelectListItem
                {
                    Value = e.Id.ToString(),
                    Text = $"{e.Name} ({e.Department})"
                })
                .ToListAsync();

            return View(model);
        }

        var task = await _context.EmployeeTasks.FindAsync(model.Id);
        if (task == null) return NotFound();

        task.Title = model.Title;
        task.Description = model.Description;
        task.Deadline = model.Deadline;
        task.EmployeeId = model.EmployeeId;

        if (model.PdfFile != null && model.PdfFile.Length > 0)
        {
            _fileService.DeleteFile(task.PdfFileName, "pdfs");
            task.PdfFileName = await _fileService.UploadFileAsync(model.PdfFile, "pdfs");
        }

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Task has been updated successfully!";
        return RedirectToAction(nameof(Index));
    }

    // 4. DELETE (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _context.EmployeeTasks.FindAsync(id);
        if (task != null)
        {
            _fileService.DeleteFile(task.PdfFileName, "pdfs");
            _context.EmployeeTasks.Remove(task);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}