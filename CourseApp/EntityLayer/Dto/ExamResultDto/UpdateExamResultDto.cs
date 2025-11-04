namespace CourseApp.EntityLayer.Dto.ExamResultDto;

public class UpdateExamResultDto
{
    public Guid Id { get; set; }  
    public byte Grade { get; set; }
    public string? ExamID { get; set; }
    public string? StudentID { get; set; }
}
