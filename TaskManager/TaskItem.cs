using System;

namespace TaskManagerApp
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? DueDate { get; set; }

        public TaskItem(int id, string title, string description = "", bool isCompleted = false, DateTime? dueDate = null)
        {
            Id = id;
            Title = title;
            Description = description;
            IsCompleted = isCompleted;
            DueDate = dueDate;
        }
        public override string ToString()
        {
            string status = IsCompleted ? "Completed" : "Pending";
            string due = DueDate.HasValue ? DueDate.Value.ToString("yyyy-MM-dd") : "No due date";
            return $"[Task {Id}] {Title} - {status} (Due: {due})\nDescription: {Description}";
        }
    }
}