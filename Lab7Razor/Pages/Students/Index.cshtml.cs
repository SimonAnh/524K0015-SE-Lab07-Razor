using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lab7Razor.Data;
using Lab7Razor.Models;
namespace Lab7Razor.Pages.Students;
public class IndexModel(SchoolContext db):PageModel {public List<Student> Items {get;set;}=new();public async Task OnGetAsync()=>Items=await db.Students.AsNoTracking().OrderBy(x=>x.StudentID).ToListAsync();}