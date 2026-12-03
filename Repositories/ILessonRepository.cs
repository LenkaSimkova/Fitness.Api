using Fitness.Api.Entities;

namespace Fitness.Api.Repositories;

public interface ILessonRepository
{
    Task<List<Lesson>> GetAllAsync();
    Task<Lesson?> GetByIdAsync(int id);
}
