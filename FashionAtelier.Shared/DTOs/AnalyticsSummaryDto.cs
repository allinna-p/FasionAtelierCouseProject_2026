namespace FashionAtelier.Shared.DTOs
{
    public class AnalyticsSummaryDto
    {
        public int OrdersCount { get; set; }

        public decimal Revenue { get; set; }

        public string MostLoadedTailor { get; set; }

        public string MostPopularModel { get; set; }

        public string MostPopularFabric { get; set; }

        public string TopManufacturer { get; set; }
    }
}