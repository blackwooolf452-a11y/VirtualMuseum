namespace VirtualMuseum.Models;

public class Visitor
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Feedback { get; set; } = "";
    public int Rating { get; set; } = 5;
    public DateTime Date { get; set; } = DateTime.Now;
}