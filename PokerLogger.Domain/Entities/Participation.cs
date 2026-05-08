using PokerLogger.Domain.Enums;

namespace PokerLogger.Domain.Entities;

public class Participation
{
    public Guid Id { get; set; }
    public Guid EventId { get; set; }
    public Guid PlayerId { get; set; }
    public int BuyIn  { get; set; }
    public int Rebuys { get; set; }
    public int FinalPosition { get; set; }
    public Status Status { get; set; }
    public decimal CashOut { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Event Event { get; set; }
    public Player Player { get; set; }
}