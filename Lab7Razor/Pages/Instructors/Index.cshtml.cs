using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lab7Razor.Data;
using Lab7Razor.Models;
namespace Lab7Razor.Pages.Instructors;
public class IndexModel(SchoolContext db):PageModel {public List<Instructor> Items {get;set;}=new();public async Task OnGetAsync()=>Items=await db.Instructors.AsNoTracking().OrderBy(x=>x.InstructorID).ToListAsync();}