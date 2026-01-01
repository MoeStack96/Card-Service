using CardService.Interface;
using CardService.Model;
using Microsoft.AspNetCore.Mvc;

namespace CardService.Controllers;

[ApiController]
[Route("api/albums")]
public class AlbumController : ControllerBase
{
    private readonly IService _cardService;

    public AlbumController(IService cardService)
    {
        _cardService = cardService;
    }

    // GET: api/albums
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Card>>> GetAllCards()
    {
        var cards = await _cardService.GetAllCardsAsync();
        return cards != null ? Ok(cards) : NotFound();
    }

    // GET: api/albums/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Card>> GetCardById(string id)
    {
        var card = await _cardService.GetCardByIdAsync(id);
        return card != null ? Ok(card) : NotFound();
    }

    // POST: api/albums
    [HttpPost]
    public async Task<ActionResult<Card>> CreateCard(CardRequest request)
    {
        var card = new Card
        {
            PlayerName = request.PlayerName,
            Number = request.Number,
            Team = request.Team,
            Position = request.Position,
            Rarity = request.Rarity,
            ImageUrl = request.ImageUrl
        };

        var createdCard = await _cardService.CreateCardAsync(card);

        return CreatedAtAction(
            nameof(GetCardById),
            new { id = createdCard!.Id },
            createdCard
        );
    }

    // PUT: api/albums/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCard(string id, CardRequest request)
    {
        var card = new Card
        {
            Id = id,
            PlayerName = request.PlayerName,
            Number = request.Number,
            Team = request.Team,
            Position = request.Position,
            Rarity = request.Rarity,
            ImageUrl = request.ImageUrl
        };

        var updated = await _cardService.UpdateCardAsync(id, card);
        if (updated == null)
            return NotFound();

        return NoContent();
    }

    // DELETE: api/albums/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCard(string id)
    {
        var success = await _cardService.DeleteCardAsync(id);
        if (!success)
            return NotFound();

        return NoContent();
    }
}
