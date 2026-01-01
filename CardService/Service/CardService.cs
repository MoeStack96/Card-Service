using CardService.Interface;
using CardService.Model;
using CardService.Data;
using Microsoft.EntityFrameworkCore;

namespace CardService.Service;

public class CardService : IService
{
    private readonly AppDbContext _context;

    public CardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Card>> GetAllCardsAsync()
    {
        return await _context.Cards.ToListAsync();
    }

    public async Task<Card?> GetCardByIdAsync(string id)
    {
        return await _context.Cards.FindAsync(id);
    }

    public async Task<Card?> CreateCardAsync(Card card)
    {
        // ensure Id is set to a unique 4-character value
        if (string.IsNullOrWhiteSpace(card.Id) || card.Id.Length != 4)
        {
            card.Id = await GenerateUniqueIdAsync(4);
        }

        _context.Cards.Add(card);
        await _context.SaveChangesAsync();
        return card;
    }

    private async Task<string> GenerateUniqueIdAsync(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        // use RNG for better randomness
        var rng = System.Security.Cryptography.RandomNumberGenerator.Create();

        string id;
        do
        {
            var buffer = new byte[length];
            rng.GetBytes(buffer);
            var sb = new System.Text.StringBuilder(length);
            for (int i = 0; i < length; i++)
            {
                // use buffer byte to pick a char
                var idx = buffer[i] % chars.Length;
                sb.Append(chars[idx]);
            }
            id = sb.ToString();
        }
        while (await _context.Cards.FindAsync(id) != null);

        return id;
    }

    public async Task<Card?> UpdateCardAsync(string id, Card card)
    {
        var existing = await _context.Cards.FindAsync(id);
        if (existing == null) return null;

        existing.PlayerName = card.PlayerName;
        existing.Number = card.Number;
        existing.Team = card.Team;
        existing.Position = card.Position;
        existing.Rarity = card.Rarity;
        existing.ImageUrl = card.ImageUrl;

        await _context.SaveChangesAsync();
        return existing;

    }

    public async Task<bool> DeleteCardAsync(string id)
    {
        var card = await _context.Cards.FindAsync(id);
        if (card == null) return false;

        _context.Cards.Remove(card);
        await _context.SaveChangesAsync();
        return true;
    }
}

