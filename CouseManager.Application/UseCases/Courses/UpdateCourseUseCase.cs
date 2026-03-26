using CourseManager.Communication.Requests;
using CouseManager.Application.Repositories;

namespace CouseManager.Application.UseCases.Courses;

public interface IUpdateCourseUseCase
{
    bool Execute(int id, RequestUpdateCourseJson request);
}

public class UpdateCourseUseCase(ICourseRepository repository) : IUpdateCourseUseCase
{
    private readonly ICourseRepository _repository = repository;

    public bool Execute(int id, RequestUpdateCourseJson request)
    {
        var course = _repository.GetById(id);
        if (course is null)
            return false;

        course.Name = request.Name;
        course.Modules = request.Modules;
        course.Type = request.Type;

        _repository.Update(course);
        return true;
    }
}
