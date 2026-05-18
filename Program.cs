using Taskhub.Services;
using Taskhub.Units;

class Program {
  private const string FilePath = "tasks.json";

  static async System.Threading.Tasks.Task Main() {
    var manager = new TaskManager();

    Console.WriteLine("=== LOADING TASKHUB TEST APP HISTORY ===");

    var loaded = await FileManager.LoadAsync<Taskhub.Units.Task>(FilePath);
    foreach (var task in loaded) {
      manager.AddTask(task);
    }

    MonitoringManager.StartMonitoring(manager);

    Console.WriteLine("=== TASKHUB TEST APP STARTED ===");

    while (true) {
      PrintMenu();
      var input = Console.ReadLine();

      while (input == null) {
        Console.WriteLine("Input cannot be empty.");
        input = Console.ReadLine();
      }

      switch (input) {
        case "1":
          CreateTask(manager);
          break;

        case "2":
          ShowTasks(manager);
          break;

        case "3":
          EditTask(manager);
          break;

        case "4":
          DeleteTask(manager);
          break;

        case "5":
          Search(manager);
          break;

        case "6":
          ShowStatistics(manager);
          break;

        case "7":
          await Save(manager);
          break;

        case "8":
          await Load(manager);
          break;

        case "0":
          Console.WriteLine("Exiting...");
          return;

        default:
          Console.WriteLine("Invalid option.");
          break;
      }
    }
  }

  // ---------------- INPUT ----------------
  static string ReadRequired(string message) {
    while (true) {
      Console.Write(message);
      var input = Console.ReadLine();
      if (!string.IsNullOrWhiteSpace(input)) {
        return input;
      }
      Console.WriteLine("Input cannot be empty.");
    }
  }


  static void PrintMenu() {
    Console.WriteLine("\n=========================");
    Console.WriteLine("1 - Create Task");
    Console.WriteLine("2 - Show Tasks");
    Console.WriteLine("3 - Edit Task");
    Console.WriteLine("4 - Delete Task");
    Console.WriteLine("5 - Search Tasks");
    Console.WriteLine("6 - Statistics");
    Console.WriteLine("7 - Save");
    Console.WriteLine("8 - Load");
    Console.WriteLine("0 - Exit");
    Console.Write("Choose: ");
  }

  // ---------------- CREATE ----------------
  static void CreateTask(TaskManager manager) {
    var title = ReadRequired("Title: ");

    Console.Write("Description: ");
    var desc = Console.ReadLine() ?? "";

    var priorityInput = ReadRequired("Priority (Low / Medium / High): ");
    if (!Enum.TryParse(priorityInput, true, out PriorityLevel priority)) {
      Console.WriteLine("Invalid priority.");
      return;
    }

    var statusInput = ReadRequired("Status (New / InProgress / Done): ");
    if (!Enum.TryParse(statusInput, true, out Taskhub.Units.TaskStatus status)) {
      Console.WriteLine("Invalid status.");
      return;
    }

    var deadlineInput = ReadRequired("Deadline (yyyy-MM-dd): ");
    if (!DateTime.TryParse(deadlineInput, out var deadline)) {
      Console.WriteLine("Invalid date.");
      return;
    }

    var task = new Taskhub.Units.Task {
      Title = title,
      Description = desc,
      Priority = priority,
      Status = status,
      Deadline = deadline,
    };

    manager.AddTask(task);

    Console.WriteLine("Task created.");
  }

  // ---------------- SHOW ----------------
  static void ShowTasks(TaskManager manager) {
    var tasks = manager.GetAllTasks();

    if (tasks.Count == 0) {
      Console.WriteLine("No tasks found.");
      return;
    }

    Console.WriteLine("\n--- ALL TASKS ---");
    foreach (var t in tasks) {
      PrintTask(t);
    }
  }

  // ---------------- EDIT ----------------
  static void EditTask(TaskManager manager) {
    var oldTitle = ReadRequired("Enter title to edit: ");
    var task = manager.FindByTitle(oldTitle).FirstOrDefault();

    if (task == null) {
      Console.WriteLine("Task not found.");
      return;
    }

    var title = ReadRequired("New title: ");

    Console.Write("New description: ");
    var desc = Console.ReadLine() ?? "";

    var priorityInput = ReadRequired("New priority (Low / Medium / High): ");
    if (!Enum.TryParse(priorityInput, true, out PriorityLevel priority)) {
      Console.WriteLine("Invalid priority.");
      return;
    }

    var statusInput = ReadRequired("New status (New / InProgress / Done): ");
    if (!Enum.TryParse(statusInput, true, out Taskhub.Units.TaskStatus status)) {
      Console.WriteLine("Invalid status.");
      return;
    }

    var deadlineInput = ReadRequired("New deadline (yyyy-MM-dd): ");
    if (!DateTime.TryParse(deadlineInput, out var deadline)) {
      Console.WriteLine("Invalid date.");
      return;
    }

    task.Title = title;
    task.Description = desc;
    task.Priority = priority;
    task.Status = status;
    task.Deadline = deadline;

    Console.WriteLine("Task updated.");
  }

  // ---------------- DELETE ----------------
  static void DeleteTask(TaskManager manager) {
    Console.Write("Enter title to delete: ");
    var title = Console.ReadLine() ?? "";

    var task = manager.FindByTitle(title).FirstOrDefault();

    if (task == null) {
      Console.WriteLine("Not found.");
      return;
    }

    manager.RemoveTask(task);
    Console.WriteLine("Deleted.");
  }

  // ---------------- SEARCH ----------------
  static void Search(TaskManager manager) {
    Console.WriteLine("Search by:");
    Console.WriteLine("1 - Title");
    Console.WriteLine("2 - Status (New / InProgress / Done)");
    Console.WriteLine("3 - Priority (Low / Medium / High)");

    var choice = ReadRequired("Search by: ");

    List<Taskhub.Units.Task> result = [];

    switch (choice) {
      case "1":
        var title = ReadRequired("Title: ");
        result = manager.FindByTitle(title);
        break;

      case "2":
        var statusInput = ReadRequired("Status: ");
        if (Enum.TryParse(statusInput, true, out Taskhub.Units.TaskStatus status))
          result = manager.FindByStatus(status);
        break;

      case "3":
        var prInput = ReadRequired("Priority: ");
        if (Enum.TryParse(prInput, true, out PriorityLevel pr))
          result = manager.FindByPriority(pr);
        break;
    }

    Console.WriteLine("\n--- RESULTS ---");
    foreach (var t in result) {
      PrintTask(t);
    }
  }

  // ---------------- STATISTICS ----------------
  static void ShowStatistics(TaskManager manager) {
    var stats = StatisticsManager.Calculate(manager);
    StatisticsManager.Print(stats);
  }

  // ---------------- SAVE ----------------
  static async System.Threading.Tasks.Task Save(TaskManager manager) {
    var tasks = manager.GetAllTasks();
    await FileManager.SaveAsync(FilePath, tasks);
    Console.WriteLine("Saved.");
  }

  // ---------------- LOAD ----------------
  static async System.Threading.Tasks.Task Load(TaskManager manager) {
    var tasks = await FileManager.LoadAsync<Taskhub.Units.Task>(FilePath);

    foreach (var t in tasks) {
      manager.AddTask(t);
    }

    Console.WriteLine("Loaded.");
  }

  // ---------------- PRINT ----------------
  static void PrintTask(Taskhub.Units.Task t) {
    Console.WriteLine($"[{t.Status}] {t.Title}");
    Console.WriteLine($"Priority: {t.Priority}");
    Console.WriteLine($"Overdue: {t.IsOverdue}");
    Console.WriteLine("----------------------");
  }
}