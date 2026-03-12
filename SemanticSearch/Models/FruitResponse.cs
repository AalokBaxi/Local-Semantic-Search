namespace SemanticSearch.Models
{
    public class FruitResponse
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public float Score { get; set; } // Show this in the UI!

    }
}
