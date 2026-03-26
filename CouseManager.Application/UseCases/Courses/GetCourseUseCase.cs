using CourseManager.Communication.Responses;
using CouseManager.Application.Repositories;

namespace CouseManager.Application.UseCases.Courses;

public interface IGetCourseUseCase
{
    ResponseCourseJson? Execute(int courseId);
}

public class GetCourseUseCase(ICourseRepository repository) : IGetCourseUseCase
{
    private readonly ICourseRepository _repository = repository;

    public ResponseCourseJson? Execute(int courseId)
    {
        var course = _repository.GetById(courseId);
        if (course is null)
            return null;

        return new ResponseCourseJson
        {
            Id = courseId,
            Name = course.Name,
            Modules = course.Modules,
            Type = course.Type
        };
    }
}
