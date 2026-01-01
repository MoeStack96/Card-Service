using CardService.Model;

namespace CardService.Interface;

public interface IService
{
    Task<IEnumerable<Card>> GetAllCardsAsync();
    Task<Card?> GetCardByIdAsync(string id);
    Task<Card?> CreateCardAsync(Card card);
    Task<Card?> UpdateCardAsync(string id, Card card);
    Task<bool> DeleteCardAsync(string id);
}
    