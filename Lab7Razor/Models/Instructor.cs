using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Lab7Razor.Models;
public partial class Instructor
{
    [Key]
    public int InstructorID { get; set; }
    [Required, StringLength(50)]
    public string FirstName { get; set; } = string.Empty;
    [Required, StringLength(50)]
    public string LastName { get; set; } = string.Empty;
    [DataType(DataType.Date)]
    public DateTime HireDate { get; set; }
}