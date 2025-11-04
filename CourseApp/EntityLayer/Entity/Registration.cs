using System.ComponentModel.DataAnnotations.Schema;

namespace CourseApp.EntityLayer.Entity;

public class Registration : BaseEntity
{
    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }
    public Guid? StudentID { get; set; }
    public Guid? CourseID { get; set; }
    public Course? Course { get; set; } = null!;
    public Student? Student { get; set; } = null!;
}
