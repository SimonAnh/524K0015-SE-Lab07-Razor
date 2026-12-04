using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lab7Razor.Data;
using Lab7Razor.Models;
namespace Lab7Razor.Pages.Enrollments;
public class EditModel(SchoolContext db):PageModel {
    [BindProperty] public Enrollment Item {get;set;}=new();
    public Microsoft.AspNetCore.Mvc.Rendering.SelectList CourseIDOptions {get;set;} = null!;
    public Microsoft.AspNetCore.Mvc.Rendering.SelectList StudentIDOptions {get;set;} = null!;
    private async Task LoadOptions() { var item=Item;
        CourseIDOptions = new(await db.Courses.AsNoTracking().ToListAsync(),"CourseID","Title", item?.CourseID);
        StudentIDOptions = new(await db.Students.AsNoTracking().ToListAsync(),"StudentID","FirstName", item?.StudentID);
        await Task.CompletedTask;
    }
    public async Task<IActionResult> OnGetAsync(int id) {var found=await db.Enrollments.FindAsync(id);if(found==null)return NotFound();Item=found;await LoadOptions();return Page();}
    public async Task<IActionResult> OnPostAsync(int id) {
        if (!await db.Courses.AnyAsync(x=>x.CourseID==Item.CourseID)) ModelState.AddModelError("Item.CourseID","Select an existing course.");
        if (!await db.Students.AnyAsync(x=>x.StudentID==Item.StudentID)) ModelState.AddModelError("Item.StudentID","Select an existing student.");
        if(!ModelState.IsValid){await LoadOptions();return Page();}
        if(id!=Item.EnrollmentID) return BadRequest();
        var current=await db.Enrollments.FindAsync(id);if(current==null)return NotFound();
        current.CourseID=Item.CourseID;
        current.StudentID=Item.StudentID;
        current.Grade=Item.Grade;
        try {await db.SaveChangesAsync();return RedirectToPage("Index");}
        catch(DbUpdateException){ModelState.AddModelError("","Save failed. Check references and values.");await LoadOptions();return Page();}
    }
}