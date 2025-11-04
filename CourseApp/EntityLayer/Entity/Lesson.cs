namespace CourseApp.EntityLayer.Entity;

public class Lesson : BaseEntity
{
    public string? Title { get; set; }
    public DateTime Date { get; set; }
    public short Duration { get; set; }
    public string? Content { get; set; }
    public Guid? CourseID { get; set; }
    public TimeSpan? Time { get; set; }

    //navigation property
    public Course? Course { get; set; } = null!;
}
