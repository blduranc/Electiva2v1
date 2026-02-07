namespace Electiva2v1.Services
{
    using System.Collections.Generic;
    using System.Linq;
    using Electiva2v1.Models;

    public class TaskService
    {
        private readonly List<TaskModel> _tasks = new();

        public IEnumerable<TaskModel> GetAll()
        {
            return _tasks;
        }

        public TaskModel? GetById(int id)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }

        public TaskModel Add(TaskModel task)
        {
            var nextId = _tasks.Count == 0 ? 1 : _tasks.Max(t => t.Id) + 1;
            task.Id = nextId;
            _tasks.Add(task);
            return task;
        }

        public bool Update(int id, TaskModel updated)
        {
            var existing = GetById(id);
            if (existing == null) return false;

            existing.Title = updated.Title;
            existing.Description = updated.Description;
            existing.IsCompleted = updated.IsCompleted;
            return true;
        }

        public bool Delete(int id)
        {
            var existing = GetById(id);
            if (existing == null) return false;
            return _tasks.Remove(existing);
        }

        public bool MarkCompleted(int id)
        {
            var existing = GetById(id);
            if (existing == null) return false;
            existing.IsCompleted = true;
            return true;
        }
    }
}
