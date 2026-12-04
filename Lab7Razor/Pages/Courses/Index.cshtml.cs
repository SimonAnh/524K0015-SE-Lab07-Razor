using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lab7Razor.Data;
using Lab7Razor.Models;
namespace Lab7Razor.Pages.Courses;
public class IndexModel(SchoolContext db):PageModel {public List<Course> Items {get;set;}=new();public async Task OnGetAsync()=>Items=await db.Courses.Include(x=>x.Department).AsNoTracking().OrderBy(x=>x.CourseID).ToListAsync();}