using CouseManager.Application.Entities;

namespace CouseManager.Application.Repositories;

public interface ICourseRepository
{
    Course Add(Course course);
    Course? GetById(int id);
    List<Course> GetAll();
    void Update(Course course);
    void Delete(int id);
}
