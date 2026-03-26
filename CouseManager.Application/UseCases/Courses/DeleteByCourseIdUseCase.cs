using CouseManager.Application.Repositories;

namespace CouseManager.Application.UseCases.Courses;

public interface IDeleteByCourseIdUseCase
{
    bool Execute(int courseId);
}

public class DeleteByCourseIdUseCase(ICourseRepository repository) : IDeleteByCourseIdUseCase
{
    private readonly ICourseRepository _repository = repository;

    public bool Execute(int courseId)
    {
        var exists = _repository.GetById(courseId) is not null;
        if (!exists)
            return false;

        _repository.Delete(courseId);
        return true;
    }
}
