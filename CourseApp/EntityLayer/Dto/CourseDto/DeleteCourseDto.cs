using System.ComponentModel.DataAnnotations;

namespace CourseApp.EntityLayer.Dto.CourseDto;

public class DeleteCourseDto
{
    [Required]
    public Guid Id { get; set; } 
    public bool IsActive { get; set; } = false;
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public string? CourseName { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public Guid? InstructorID { get; set; }
}
