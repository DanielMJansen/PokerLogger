using PokerLogger.Domain.Enums;

namespace PokerLogger.Domain.Entities;

public class Event
{
    public Guid Id { get; set; }
    public User User { get; set; } 
    public Guid UserId { get; set; }
    public string Title { get; set; }
    public DateTime Date { get; set; }
    public string Local { get; set; }
    public GameMode GameMode {get; set;}
    public Modality Modality {get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    public ICollection<Participation> Participations { get; set; }
}