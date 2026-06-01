namespace FashionAtelier.Server.Models
{
    public class AdminClientItem
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public class AdminTailorItem
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
    }

    public class AdminModelItem
    {
        public int Id { get; set; }
        public string ModelNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal FabricConsumption { get; set; }
        public decimal SewingPrice { get; set; }
    }

    public class AdminFabricItem
    {
        public int Id { get; set; }
        public string FabricNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Width { get; set; }
        public decimal PricePerMeter { get; set; }
        public string Color { get; set; } = string.Empty;
    }
}