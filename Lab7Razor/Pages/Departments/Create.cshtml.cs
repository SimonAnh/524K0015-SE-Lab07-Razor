using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lab7Razor.Data;
using Lab7Razor.Models;
namespace Lab7Razor.Pages.Departments;
public class CreateModel(SchoolContext db):PageModel {
    [BindProperty] public Department Item {get;set;}=new();

    private async Task LoadOptions() { var item=Item;

        await Task.CompletedTask;
    }
    public async Task<IActionResult> OnGetAsync(int id) {Item = new(); await LoadOptions(); return Page();}
    public async Task<IActionResult> OnPostAsync(int id) {

        if(!ModelState.IsValid){await LoadOptions();return Page();}
        Item.DepartmentID=0;db.Add(Item);
        try {await db.SaveChangesAsync();return RedirectToPage("Index");}
        catch(DbUpdateException){ModelState.AddModelError("","Save failed. Check references and values.");await LoadOptions();return Page();}
    }
}