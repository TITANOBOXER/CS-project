namespace Taskhub.Units {
  public class Task {
    public Guid Id { get; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public PriorityLevel Priority { get; set; }
    public DateTime Deadline { get; set; }
    public TaskStatus Status { get; set; }
    public bool IsOverdue =>
        Deadline < DateTime.Now && Status != TaskStatus.Done;
  }
}