public class ActivityLogger
{
    private static ActivityLogger _instance;
    private readonly ApplicationDbContext _db = new();

    private ActivityLogger() { }

    public static ActivityLogger Instance => _instance ??= new ActivityLogger();

    public void Log(string action)
    {
        var log = new Log { Description = action };
        _db.Logs.Add(log);
        _db.SaveChanges();
    }

    public List<Log> GetRecentLogs(int count = 10)
    {
        return _db.Logs.OrderByDescending(l => l.Id).Take(count).ToList();
    }

    public List<Log> GetAllLogs() => _db.Logs.OrderByDescending(l => l.Id).ToList();
}