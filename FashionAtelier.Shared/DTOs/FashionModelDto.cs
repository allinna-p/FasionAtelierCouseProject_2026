using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FashionAtelier.Shared.DTOs
{
    public class FashionModelDto
    {
        public int Id { get; set; }

        public string ModelNumber { get; set; }

        public string Name { get; set; }

        public int RecommendedFabricId { get; set; }

        public string RecommendedFabricName { get; set; }

        public decimal FabricConsumption { get; set; }

        public decimal SewingPrice { get; set; }

        public decimal TotalPrice { get; set; }

        public string Description { get; set; }
    }
}
