using Microsoft.AspNetCore.Mvc;
using SemanticSearch.Models;
using SemanticSearch.Services;

[ApiController]
[Route("api/[controller]")]
public class FruitsController : ControllerBase
{
    private readonly ISearchService _searchService;

    public FruitsController(ISearchService searchService)
    {
        _searchService = searchService;
    }

    [HttpGet("autocomplete")]
    public IActionResult Get([FromQuery] string q)
    {
        if (string.IsNullOrWhiteSpace(q)) return Ok(new List<FruitResponse>());

        var searchResults = _searchService.Search(q, limit: 10);

        var response = searchResults.Select(result => new FruitResponse
        {
            Id = result.Item.Id,
            Code = result.Item.Code,
            Description = result.Item.Description,
            Score = (float)Math.Round(result.Score, 3) // Round for readability
        });

        return Ok(response);
    }
}
