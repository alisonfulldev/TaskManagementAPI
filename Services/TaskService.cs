using TaskManagerApi.Models;

namespace TaskManagerApi.Services
{
    public class TaskService : ITaskService
    {
        private readonly List<TaskItem> _tasks = new();

        public TaskItem Create(TaskItem task)
        {
            Validate(task);

            _tasks.Add(task);
            return task;
        }

        public List<TaskItem> GetAll()
        {
            return _tasks;
        }

        public TaskItem? GetById(Guid id)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }

        public TaskItem? Update(Guid id, TaskItem updatedTask)
        {
            var task = GetById(id);

            if (task == null)
                return null;

            Validate(updatedTask);

            task.Name = updatedTask.Name;
            task.Description = updatedTask.Description;
            task.Priority = updatedTask.Priority;
            task.DueDate = updatedTask.DueDate;
            task.Status = updatedTask.Status;

            return task;
        }

        public bool Delete(Guid id)
        {
            var task = GetById(id);

            if (task == null)
                return false;

            _tasks.Remove(task);
            return true;
        }

        // 🔥 REGRAS DE NEGÓCIO AQUI
        private void Validate(TaskItem task)
        {
            if (string.IsNullOrWhiteSpace(task.Name) || task.Name.Length > 100)
                throw new Exception("Nome inválido");

            if (task.Description?.Length > 500)
                throw new Exception("Descrição muito longa");

            if (task.DueDate < DateTime.Now)
                throw new Exception("Data não pode estar no passado");

            var validPriorities = new[] { "low", "medium", "high" };
            if (!validPriorities.Contains(task.Priority.ToLower()))
                throw new Exception("Prioridade inválida");

            var validStatus = new[] { "pending", "inprogress", "completed" };
            if (!validStatus.Contains(task.Status.ToLower()))
                throw new Exception("Status inválido");
        }
    }
}