using Fitness.Api.Entities;
using Fitness.Api.Repositories;

namespace Fitness.Api.Services;

public class LessonService
{
    private readonly ILessonRepository _repository;

    public LessonService(ILessonRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Lesson>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Lesson?> GetByIdAsync(int id)
    {
        if (id <= 0)
        {
            return null;
        }

        return await _repository.GetByIdAsync(id);
    }
}
