using TaskManagerApi.Models;

namespace TaskManagerApi.Services
{
    public interface ITaskService
    {
        TaskItem Create(TaskItem task);
        List<TaskItem> GetAll();
        TaskItem? GetById(Guid id);
        TaskItem? Update(Guid id, TaskItem task);
        bool Delete(Guid id);
    }
}