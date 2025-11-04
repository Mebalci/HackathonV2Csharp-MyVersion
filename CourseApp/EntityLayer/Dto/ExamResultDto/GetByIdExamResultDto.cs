namespace CourseApp.EntityLayer.Dto.ExamResultDto;

public class GetByIdExamResultDto
{
    public Guid Id { get; set; } 
    public byte Grade { get; set; }
    public string Name { get; set; }   
    public string Surname { get; set; }
    public string? ExamID { get; set; }
    public string? StudentID { get; set; }
}
