using System;

namespace FashionAtelier.Shared.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }

        public int ClientId { get; set; }

        public string ClientName { get; set; }

        public int TailorId { get; set; }

        public string TailorName { get; set; }

        public int ModelId { get; set; }

        public string ModelName { get; set; }

        public string ModelNumber { get; set; }

        public int FabricId { get; set; }

        public string FabricName { get; set; }

        public string FabricNumber { get; set; }

        public DateTime AcceptedAt { get; set; }

        public DateTime? CompletedAt { get; set; }

        public string Status { get; set; }

        public decimal TotalPrice { get; set; }

        public decimal FabricConsumption { get; set; }
    }
}