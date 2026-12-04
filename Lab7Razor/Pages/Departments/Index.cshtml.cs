using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lab7Razor.Data;
using Lab7Razor.Models;
namespace Lab7Razor.Pages.Departments;
public class IndexModel(SchoolContext db):PageModel {public List<Department> Items {get;set;}=new();public async Task OnGetAsync()=>Items=await db.Departments.AsNoTracking().OrderBy(x=>x.DepartmentID).ToListAsync();}