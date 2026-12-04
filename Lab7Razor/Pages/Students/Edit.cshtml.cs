using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lab7Razor.Data;
using Lab7Razor.Models;
namespace Lab7Razor.Pages.Students;
public class EditModel(SchoolContext db):PageModel {
    [BindProperty] public Student Item {get;set;}=new();

    private async Task LoadOptions() { var item=Item;

        await Task.CompletedTask;
    }
    public async Task<IActionResult> OnGetAsync(int id) {var found=await db.Students.FindAsync(id);if(found==null)return NotFound();Item=found;await LoadOptions();return Page();}
    public async Task<IActionResult> OnPostAsync(int id) {

        if(!ModelState.IsValid){await LoadOptions();return Page();}
        if(id!=Item.StudentID) return BadRequest();
        var current=await db.Students.FindAsync(id);if(current==null)return NotFound();
        current.FirstName=Item.FirstName;
        current.LastName=Item.LastName;
        current.EnrollmentDate=Item.EnrollmentDate;
        try {await db.SaveChangesAsync();return RedirectToPage("Index");}
        catch(DbUpdateException){ModelState.AddModelError("","Save failed. Check references and values.");await LoadOptions();return Page();}
    }
}