using CourseManager.Communication.Responses;
using CouseManager.Application.Repositories;

namespace CouseManager.Application.UseCases.Courses;

public interface IGetAllCoursesUseCase
{
    ResponseAllCoursesJson Execute();
}

public class GetAllCoursesUseCase(ICourseRepository repository) : IGetAllCoursesUseCase
{       
   private readonly ICourseRepository _repository = repository;

    public ResponseAllCoursesJson Execute()
   {
       return new ResponseAllCoursesJson
       {
           Courses = _repository.GetAll()
               .Select(course => new ResponseShortCourseJson
               {
                   Id = course.Id,
                   Name = course.Name
               })
               .ToList()
       };
    }
}

