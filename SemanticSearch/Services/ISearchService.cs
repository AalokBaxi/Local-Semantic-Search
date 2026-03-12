using SemanticSearch.Models;

namespace SemanticSearch.Services
{
    public interface ISearchService
    {
        // This will return the top matched fruits based on the query string
        IEnumerable<(FruitItem Item, float Score)> Search(string query, int limit = 5);
    }
}
