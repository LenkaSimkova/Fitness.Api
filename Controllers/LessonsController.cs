using Fitness.Api.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Fitness.Api.Controllers;

[ApiController]
[Route("api/lessons")]
public class LessonsController : ControllerBase
{
    private static readonly List<Lesson> Lessons = new List<Lesson>
    {
        new Lesson
        {
            Id = 1,
            Name = "Jóga",
            Date = new DateOnly(2027, 1, 20),
            StartTime = new TimeOnly(16, 0),
            DurationMinutes = 60,
            Capacity = 12,
            TrainerId = 1
        },
        new Lesson
        {
            Id = 2,
            Name = "Spinning",
            Date = new DateOnly(2027, 1, 20),
            StartTime = new TimeOnly(17, 30),
            DurationMinutes = 45,
            Capacity = 16,
            TrainerId = 2
        },
        new Lesson
        {
            Id = 3,
            Name = "Kruhový trénink",
            Date = new DateOnly(2027, 1, 21),
            StartTime = new TimeOnly(18, 0),
            DurationMinutes = 50,
            Capacity = 10,
            TrainerId = 3
        }
    };

    [HttpGet]
    public ActionResult<List<Lesson>> GetLessons()
    {
        return Ok(Lessons);
    }
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Lesson> GetLesson(int id)
    {
        Lesson? lesson = Lessons.Find(lesson => lesson.Id == id);

        if (lesson == null)
        {
            return NotFound();
        }

        return Ok(lesson);
    }
}
