using System.ComponentModel.DataAnnotations;
using Taskhub.Units;

namespace Taskhub.Services {
  public class TaskStatistics {
    public int Total { get; set; }
    public int Done { get; set; }
    public int Overdue { get; set; }

    public int HighPriority { get; set; }
    public int MediumPriority { get; set; }
    public int LowPriority { get; set; }
  }

  public static class StatisticsManager {
    public static TaskStatistics Calculate(TaskManager manager) {
      var stats = new TaskStatistics();
      var tasks = manager.GetAllTasks();

      foreach (var task in tasks) {
        stats.Total++;

        if (task.Status == Units.TaskStatus.Done)
          stats.Done++;

        if (task.IsOverdue)
          stats.Overdue++;

        switch (task.Priority) {
          case PriorityLevel.High:
            stats.HighPriority++;
            break;
          case PriorityLevel.Medium:
            stats.MediumPriority++;
            break;
          case PriorityLevel.Low:
            stats.LowPriority++;
            break;
        }
      }

      return stats;
    }

    public static void Print(TaskStatistics stats) {
      Console.WriteLine($"Total tasks: {stats.Total}");
      Console.WriteLine($"Done: {stats.Done}");
      Console.WriteLine($"Overdue: {stats.Overdue}");
      Console.WriteLine($"High Priority: {stats.HighPriority}");
      Console.WriteLine($"Medium Priority: {stats.MediumPriority}");
      Console.WriteLine($"Low Priority: {stats.LowPriority}");
    }
  }
}