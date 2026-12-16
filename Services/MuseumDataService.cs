using VirtualMuseum.Models;

namespace VirtualMuseum.Services;

public class MuseumDataService
{
    public List<Exhibit> Exhibits { get; set; } = new()
    {
        new Exhibit
        {
            Id = 1,
            Name = "Древний камень",
            Description = "Камень с резьбой эпохи Ахеменидов.",
            Category = "Исторический",
            ImageUrl = "https://picsum.photos/300/200?random=1",
            Latitude = 29.935, Longitude = 52.891
        },
        new Exhibit
        {
            Id = 2,
            Name = "Миниатюра",
            Description = "Персидская миниатюра эпохи Сефевидов.",
            Category = "Художественный",
            ImageUrl = "https://picsum.photos/300/200?random=2",
            Latitude = 32.654, Longitude = 51.667
        },
        new Exhibit
        {
            Id = 3,
            Name = "Древняя керамика",
            Description = "Керамика цивилизации Элам.",
            Category = "Археологический",
            ImageUrl = "https://picsum.photos/300/200?random=3",
            Latitude = 30.283, Longitude = 57.083
        }
    };

    public List<Tour> Tours { get; set; } = new();
    public List<Visitor> Visitors { get; set; } = new();

    private int _tourId = 1;
    private int _visitorId = 1;

    public void AddTour(Tour tour)
    {
        tour.Id = _tourId++;
        Tours.Add(tour);
    }

    public void RemoveTour(int id) => Tours.RemoveAll(t => t.Id == id);

    public void AddVisitor(Visitor v)
    {
        v.Id = _visitorId++;
        v.Date = DateTime.Now;
        Visitors.Add(v);
    }
}
