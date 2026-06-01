namespace FashionAtelier.Server.Models
{
    public class AdminModelCatalogItem
    {
        public int Id { get; set; }

        public string ModelNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        public int RecommendedFabricId { get; set; }
        public string RecommendedFabricName { get; set; } = string.Empty;

        public decimal FabricConsumption { get; set; }
        public decimal SewingPrice { get; set; }
        public decimal TotalPrice { get; set; }

        public string Description { get; set; } = string.Empty;
    }
}