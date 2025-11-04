using System.ComponentModel.DataAnnotations;

namespace CourseApp.EntityLayer.Dto.StudentDto;

public class GetByIdStudentDto
{
    public string Id { get; set; }
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public string? Fullname => $"{Name} {Surname}";
    public DateTime BirthDate { get; set; }  

    [Required, RegularExpression(@"^\d{11}$", ErrorMessage = "TC 11 haneli olmalıdır.")]
    public string? TC { get; set; }
}
