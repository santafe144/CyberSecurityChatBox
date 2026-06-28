public class TaskManager
{
    private readonly TaskStorageHelper _storage = new();
    private readonly ActivityLogger _logger = ActivityLogger.Instance; // we'll create later

    public string AddTask(string title, string description, string reminder)
    {
        var task = new Task
        {
            Title = title,
            Description = description,
            Reminder = reminder
        };
        _storage.AddTask(task);
        _logger.Log($"Task added: '{title}'" + (string.IsNullOrEmpty(reminder) ? "" : $" (Reminder set for {reminder})"));
        return $"Task added: '{title}'. " + (string.IsNullOrEmpty(reminder) ? "" : $"Reminder set for {reminder}.");
    }

    public List<Task> GetAllTasks() => _storage.LoadTasks();

    public void MarkAsComplete(int id)
    {
        _storage.MarkAsComplete(id);
        var task = _storage.LoadTasks().First(t => t.Id == id);
        _logger.Log($"Task marked complete: '{task.Title}'");
    }

    public void DeleteTask(int id)
    {
        var task = _storage.LoadTasks().First(t => t.Id == id);
        _storage.DeleteTask(id);
        _logger.Log($"Task deleted: '{task.Title}'");
    }
}