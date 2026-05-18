using Taskhub.Units;

namespace Taskhub.Services {
  public delegate void TaskAction(Units.Task task);
  public class TaskManager {
    private readonly Dictionary<Guid, Units.Task> _tasks = [];
    private readonly Lock _lock = new();

    public void ExecuteForEach(TaskAction action) {
      List<Units.Task> snapshot = GetAllTasks();
      foreach (var task in snapshot) {
        action(task);
      }
    }

    public List<Units.Task> GetAllTasks() {
      lock (_lock) {
        return [.. _tasks.Values];
      }
    }

    public void AddTask(Units.Task task) {
      ArgumentNullException.ThrowIfNull(task);
      lock (_lock) {
        _tasks[task.Id] = task;
      }
    }

    public void RemoveTask(Units.Task task) {
      ArgumentNullException.ThrowIfNull(task);
      lock (_lock) {
        _tasks.Remove(task.Id);
      }
    }

    public List<Units.Task> FindByTitle(string title) {
      lock (_lock) {
        return [.. _tasks.Values.Where(t => t.Title.Contains(title, StringComparison.OrdinalIgnoreCase))];
      }
    }

    public List<Units.Task> FindByStatus(Units.TaskStatus status) {
      lock (_lock) {
        return [.. _tasks.Values.Where(t => t.Status == status)];
      }
    }

    public List<Units.Task> FindByPriority(Units.PriorityLevel priority) {
      lock (_lock) {
        return [.. _tasks.Values.Where(t => t.Priority == priority)];
      }
    }

    public List<Units.Task> GetCompletedTasks() {
      return FindByStatus(Units.TaskStatus.Done);
    }

    public List<Units.Task> GetUncompletedTasks() {
      lock (_lock) {
        return [.. _tasks.Values.Where(t => t.Status != Units.TaskStatus.Done)];
      }
    }

    public List<Units.Task> GetHighPriorityTasks() {
      return FindByPriority(PriorityLevel.High);
    }

    public List<Units.Task> GetOverdueTasks() {
      lock (_lock) {
        return [.. _tasks.Values.Where(t => t.IsOverdue)];
      }
    }
  }
}