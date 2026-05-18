using Taskhub.Units;

namespace Taskhub.Services {
  public static class MonitoringManager {
    public static void StartMonitoring(TaskManager manager) {
      System.Threading.Tasks.Task.Run(async () => {
        while (true) {
          var overdueTasks = manager.GetOverdueTasks();

          foreach (var task in overdueTasks) {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine(
                $"[WARNING] Task overdue: {task.Title}");

            Console.ResetColor();
          }

          await System.Threading.Tasks.Task.Delay(5000);
        }
      });
    }
  }
}