namespace CourseApp.EntityLayer.Dto.ExamDto;

public class GetByIdExamDto
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public DateTime Date { get; set; }
}
