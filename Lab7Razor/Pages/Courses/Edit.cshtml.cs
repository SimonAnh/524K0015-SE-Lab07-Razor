using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lab7Razor.Data;
using Lab7Razor.Models;
namespace Lab7Razor.Pages.Courses;
public class EditModel(SchoolContext db):PageModel {
    [BindProperty] public Course Item {get;set;}=new();
    public Microsoft.AspNetCore.Mvc.Rendering.SelectList DepartmentIDOptions {get;set;} = null!;
    private async Task LoadOptions() { var item=Item;
        DepartmentIDOptions = new(await db.Departments.AsNoTracking().ToListAsync(),"DepartmentID","Name", item?.DepartmentID);
        await Task.CompletedTask;
    }
    public async Task<IActionResult> OnGetAsync(int id) {var found=await db.Courses.FindAsync(id);if(found==null)return NotFound();Item=found;await LoadOptions();return Page();}
    public async Task<IActionResult> OnPostAsync(int id) {
        if (!await db.Departments.AnyAsync(x=>x.DepartmentID==Item.DepartmentID)) ModelState.AddModelError("Item.DepartmentID","Select an existing department.");
        if(!ModelState.IsValid){await LoadOptions();return Page();}
        if(id!=Item.CourseID) return BadRequest();
        var current=await db.Courses.FindAsync(id);if(current==null)return NotFound();
        current.Title=Item.Title;
        current.Credits=Item.Credits;
        current.DepartmentID=Item.DepartmentID;
        try {await db.SaveChangesAsync();return RedirectToPage("Index");}
        catch(DbUpdateException){ModelState.AddModelError("","Save failed. Check references and values.");await LoadOptions();return Page();}
    }
}