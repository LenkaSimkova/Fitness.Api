using Fitness.Api.Entities;
using Fitness.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Fitness.Api.Controllers;

[ApiController]
[Route("api/lessons")]
public class LessonsController : ControllerBase
{
    private readonly LessonService _service;

    public LessonsController(LessonService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<Lesson>>> GetLessons()
    {
        List<Lesson> lessons = await _service.GetAllAsync();
        return Ok(lessons);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Lesson>> GetLesson(int id)
    {
        Lesson? lesson = await _service.GetByIdAsync(id);

        if (lesson == null)
        {
            return NotFound();
        }

        return Ok(lesson);
    }
}
