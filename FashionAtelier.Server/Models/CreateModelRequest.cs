namespace FashionAtelier.Server.Models
{
    public class CreateModelRequest
    {
        public string ModelNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int RecommendedFabricId { get; set; }
        public decimal FabricConsumption { get; set; }
        public decimal SewingPrice { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}