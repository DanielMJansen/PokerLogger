using PokerLogger.Domain.Enums;

namespace PokerLogger.Domain.Entities;

public class Player
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public GameplayStyle GameplayStyle { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    public ICollection<Participation> Participations { get; set; }
}