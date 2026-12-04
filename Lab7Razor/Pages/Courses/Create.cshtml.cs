using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lab7Razor.Data;
using Lab7Razor.Models;
namespace Lab7Razor.Pages.Courses;
public class CreateModel(SchoolContext db):PageModel {
    [BindProperty] public Course Item {get;set;}=new();
    public Microsoft.AspNetCore.Mvc.Rendering.SelectList DepartmentIDOptions {get;set;} = null!;
    private async Task LoadOptions() { var item=Item;
        DepartmentIDOptions = new(await db.Departments.AsNoTracking().ToListAsync(),"DepartmentID","Name", item?.DepartmentID);
        await Task.CompletedTask;
    }
    public async Task<IActionResult> OnGetAsync(int id) {Item = new(); await LoadOptions(); return Page();}
    public async Task<IActionResult> OnPostAsync(int id) {
        if (!await db.Departments.AnyAsync(x=>x.DepartmentID==Item.DepartmentID)) ModelState.AddModelError("Item.DepartmentID","Select an existing department.");
        if(!ModelState.IsValid){await LoadOptions();return Page();}
        Item.CourseID=0;db.Add(Item);
        try {await db.SaveChangesAsync();return RedirectToPage("Index");}
        catch(DbUpdateException){ModelState.AddModelError("","Save failed. Check references and values.");await LoadOptions();return Page();}
    }
}