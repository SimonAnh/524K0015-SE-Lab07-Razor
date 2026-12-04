using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lab7Razor.Data;
using Lab7Razor.Models;
namespace Lab7Razor.Pages.Enrollments;
public class IndexModel(SchoolContext db):PageModel {public List<Enrollment> Items {get;set;}=new();public async Task OnGetAsync()=>Items=await db.Enrollments.Include(x=>x.Course).Include(x=>x.Student).AsNoTracking().OrderBy(x=>x.EnrollmentID).ToListAsync();}