using Fitness.Api.Entities;

namespace Fitness.Api.Repositories;

public class InMemoryLessonRepository : ILessonRepository
{
    private readonly List<Lesson> Lessons = new List<Lesson>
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

    public Task<List<Lesson>> GetAllAsync()
    {
        return Task.FromResult(Lessons);
    }

    public Task<Lesson?> GetByIdAsync(int id)
    {
        Lesson? lesson = Lessons.Find(lesson => lesson.Id == id);
        return Task.FromResult(lesson);
    }
}
