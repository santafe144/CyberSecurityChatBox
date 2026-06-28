public class TaskStorageHelper
{
    private readonly ApplicationDbContext _db = new();

    public List<Task> LoadTasks() => _db.Tasks.ToList();

    public void AddTask(Task task)
    {
        _db.Tasks.Add(task);
        _db.SaveChanges();
    }

    public void MarkAsComplete(int id)
    {
        var task = _db.Tasks.FirstOrDefault(t => t.Id == id);
        if (task != null)
        {
            task.IsComplete = true;
            _db.Tasks.Update(task);
            _db.SaveChanges();
        }
    }

    public void DeleteTask(int id)
    {
        var task = _db.Tasks.FirstOrDefault(t => t.Id == id);
        if (task != null)
        {
            _db.Tasks.Remove(task);
            _db.SaveChanges();
        }
    }
}