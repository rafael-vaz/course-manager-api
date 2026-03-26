using CourseManager.Communication.Enums;

namespace CourseManager.Communication.Responses;

public class ResponseCourseJson
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Modules { get; set; } = 0;
    public CourseType Type { get; set; } = CourseType.Undergraduate;

}
