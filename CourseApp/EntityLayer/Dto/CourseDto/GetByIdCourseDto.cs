namespace CourseApp.EntityLayer.Dto.CourseDto;

public class GetByIdCourseDto
{
    public Guid Id { get; set; } 
    public bool IsActive { get; set; } = false;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public string? CourseName { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public Guid? InstructorID { get; set; }
}
