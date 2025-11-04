namespace CourseApp.EntityLayer.Dto.ExamResultDto;

public class GetByIdExamResultDetailDto
{
    public Guid Id { get; set; } 
    public byte Grade { get; set; }
    public string StudentName { get; set; } = null!;
    public string StudentSurname { get; set; } = null!;
    public string StudentFullName => $"{StudentName} {StudentSurname}";
    public string ExamName { get; set; } = null!;
    public string? ExamID { get; set; }
    public string? StudentID { get; set; }
}
