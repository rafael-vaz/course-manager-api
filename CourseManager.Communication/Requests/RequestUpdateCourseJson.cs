using CourseManager.Communication.Enums;

namespace CourseManager.Communication.Requests;

public class RequestUpdateCourseJson
{
    public string Name { get; set; } = string.Empty;
    public int Modules { get; set; } = 0;
    public CourseType Type { get; set; } = CourseType.Undergraduate;

}
