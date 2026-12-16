namespace VirtualMuseum.Models;

public class Tour
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public DateTime ScheduledDate { get; set; } = DateTime.Today;
    public string GuideName { get; set; } = "";
    public List<int> ExhibitIds { get; set; } = new();
    public int MaxVisitors { get; set; } = 20;
}