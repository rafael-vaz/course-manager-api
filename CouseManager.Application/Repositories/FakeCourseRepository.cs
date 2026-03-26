using CouseManager.Application.Entities;
using System.Collections.Concurrent;

namespace CouseManager.Application.Repositories;

public class FakeCourseRepository : ICourseRepository
{
    private readonly ConcurrentDictionary<int, Course> _courses = new();
    private int _nextId = 1;

    public Course Add(Course course)
    {
        course.Id = _nextId++;
        _courses[course.Id] = course;
        return course;
    }

    public Course? GetById(int id)
    {
        _courses.TryGetValue(id, out var course);
        return course;
    }

    public List<Course> GetAll()
    {
        return _courses.Values.ToList();
    }

    public void Update(Course course)
    {
        if (_courses.ContainsKey(course.Id))
            _courses[course.Id] = course;
    }

    public void Delete(int id)
    {
        _courses.TryRemove(id, out _);
    }
}
