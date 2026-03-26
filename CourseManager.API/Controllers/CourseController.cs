using CourseManager.Communication.Requests;
using CourseManager.Communication.Responses;
using CouseManager.Application.UseCases.Courses;
using Microsoft.AspNetCore.Mvc;

namespace CourseManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CourseController : ControllerBase
{
    private readonly IRegisterCourseUseCase _registerCourseUseCase;
    private readonly IUpdateCourseUseCase _updateCourseUseCase;
    private readonly IGetAllCoursesUseCase _getAllCoursesUseCase;
    private readonly IGetCourseUseCase _getCourseUseCase;
    private readonly IDeleteByCourseIdUseCase _deleteByCourseIdUseCase;

    public CourseController(
        IRegisterCourseUseCase registerCourseUseCase,
        IUpdateCourseUseCase updateCourseUseCase,
        IGetAllCoursesUseCase getAllCoursesUseCase,
        IGetCourseUseCase getCourseUseCase,
        IDeleteByCourseIdUseCase deleteByCourseIdUseCase)
    {
        _registerCourseUseCase = registerCourseUseCase;
        _updateCourseUseCase = updateCourseUseCase;
        _getAllCoursesUseCase = getAllCoursesUseCase;
        _getCourseUseCase = getCourseUseCase;
        _deleteByCourseIdUseCase = deleteByCourseIdUseCase;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ResponseRegisteredCourseJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public IActionResult CreateCourse([FromBody] RequestRegisterCourseJson register)
    {
        var response = _registerCourseUseCase.Execute(register);
        return Created(string.Empty, response);
    }

    [HttpPut]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public IActionResult UpdateCourse([FromRoute] int id, [FromBody] RequestUpdateCourseJson request)
    {
        var updated = _updateCourseUseCase.Execute(id, request);
        if (!updated)
            return NotFound(new ResponseErrorJson { Errors = ["Course not found."] });

        return NoContent();
    }

    [HttpGet]
    [ProducesResponseType(typeof(ResponseAllCoursesJson), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult GetAll()
    {
        var response = _getAllCoursesUseCase.Execute();
        if (response.Courses.Count == 0)
            return NoContent();
        return Ok(response);
    }

    [HttpGet]
    [Route("{id}")]   
    [ProducesResponseType(typeof(ResponseCourseJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public IActionResult Get(int id)
    {
        var response = _getCourseUseCase.Execute(id);
        if (response is null)
            return NotFound(new ResponseErrorJson { Errors = ["Course not found."] });

        return Ok(response);
    }

    [HttpDelete]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        var deleted = _deleteByCourseIdUseCase.Execute(id);
        if (!deleted)
            return NotFound(new ResponseErrorJson { Errors = ["Course not found."] });

        return NoContent();
    }

}
