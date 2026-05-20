using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DemoDatabase.Data;
using DemoDatabase.Models;

namespace DemoDatabase.Controllers;

public class StudentController : Controller
{
    private readonly AppDbContext _context;

    public StudentController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var students = _context.Students.Include(s => s.Grade);
        return View(await students.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var student = await _context.Students
            .Include(s => s.Grade)
            .FirstOrDefaultAsync(m => m.StudentId == id);
        if (student == null) return NotFound();

        return View(student);
    }

    public IActionResult Create()
    {
        ViewData["GradeId"] = new SelectList(_context.Grades, "GradeId", "GradeName");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("StudentId,FirstName,LastName,GradeId")] Student student)
    {
        ModelState.Remove("Grade");
        if (ModelState.IsValid)
        {
            _context.Add(student);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["GradeId"] = new SelectList(_context.Grades, "GradeId", "GradeName", student.GradeId);
        return View(student);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var student = await _context.Students.FindAsync(id);
        if (student == null) return NotFound();
        ViewData["GradeId"] = new SelectList(_context.Grades, "GradeId", "GradeName", student.GradeId);
        return View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("StudentId,FirstName,LastName,GradeId")] Student student)
    {
        if (id != student.StudentId) return NotFound();

        ModelState.Remove("Grade");
        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(student);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StudentExists(student.StudentId)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["GradeId"] = new SelectList(_context.Grades, "GradeId", "GradeName", student.GradeId);
        return View(student);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var student = await _context.Students
            .Include(s => s.Grade)
            .FirstOrDefaultAsync(m => m.StudentId == id);
        if (student == null) return NotFound();

        return View(student);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student != null)
        {
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool StudentExists(int id) => _context.Students.Any(e => e.StudentId == id);
}
