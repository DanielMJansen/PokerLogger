using PokerLogger.Domain.Entities;

namespace PokerLogger.Application.Interfaces;

public interface IEventRepository
{
    Task<List<Event?>> GetAllAsync();
    Task<Event?> GetByIdAsync(Guid eventId, Guid userId);
    Task<Event?> GetByUserAsync(string userName);
    Task CreateAsync(Event ev);
    Task UpdateAsync(Event ev);
    Task DeleteAsync(Guid eventId);
}