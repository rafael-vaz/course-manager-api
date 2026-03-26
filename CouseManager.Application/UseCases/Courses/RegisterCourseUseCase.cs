using CourseManager.Communication.Requests;
using CourseManager.Communication.Responses;
using CouseManager.Application.Entities;
using CouseManager.Application.Repositories;

namespace CouseManager.Application.UseCases.Courses;

public interface IRegisterCourseUseCase
{
    ResponseRegisteredCourseJson Execute(RequestRegisterCourseJson request);
}

public class RegisterCourseUseCase(ICourseRepository repository) : IRegisterCourseUseCase
{
    private readonly ICourseRepository _repository = repository;

    public ResponseRegisteredCourseJson Execute(RequestRegisterCourseJson request)
    {
        var course = new Course
        {
            Name = request.Name,
            Modules = request.Modules,
            Type = request.Type
        };
        var added = _repository.Add(course);
        return new ResponseRegisteredCourseJson
        {
            Id = added.Id,
            Name = added.Name
        };
    }
}
