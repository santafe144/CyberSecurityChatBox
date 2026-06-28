public class Log
{
    public int Id { get; set; }
    public string Description { get; set; }
    public string CreatedAt { get; set; } = DateTime.Now.ToString("[HH:mm]");
}