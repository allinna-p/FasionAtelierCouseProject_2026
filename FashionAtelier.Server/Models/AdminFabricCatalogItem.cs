namespace FashionAtelier.Server.Models
{
    public class AdminFabricCatalogItem
    {
        public int Id { get; set; }

        public string FabricNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        public int ManufacturerId { get; set; }
        public string ManufacturerName { get; set; } = string.Empty;

        public decimal Width { get; set; }
        public decimal PricePerMeter { get; set; }

        public string Color { get; set; } = string.Empty;
    }
}