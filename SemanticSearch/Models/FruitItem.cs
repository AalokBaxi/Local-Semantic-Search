namespace SemanticSearch.Models
{
    public class FruitItem
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public float[] Vector { get; set; }        
    }
}
