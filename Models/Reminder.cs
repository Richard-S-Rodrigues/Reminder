namespace Reminder.Models;

public class Reminder
{
    public Guid Id { get; set; } = Guid.NewGuid(); 
    public string Message { get; set; }            
    public DateTime SendedAt { get; set; } = DateTime.UtcNow; 
    public DateTime ScheduledAt { get; set; }      
    public bool IsProcessed { get; set; } = false;
}