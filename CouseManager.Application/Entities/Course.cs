using CourseManager.Communication.Enums;

namespace CouseManager.Application.Entities;

public class Course
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Modules { get; set; }
    public CourseType Type { get; set; }
}
