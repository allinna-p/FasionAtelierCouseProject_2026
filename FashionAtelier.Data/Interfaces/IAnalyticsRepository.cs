using System;
using System.Collections.Generic;
using FashionAtelier.Shared.DTOs;

namespace FashionAtelier.Data.Interfaces
{
    public interface IAnalyticsRepository
    {
        AnalyticsSummaryDto GetSummary(DateTime dateFrom, DateTime dateTo);

        List<AnalyticsItemDto> GetOrdersByClients(DateTime dateFrom, DateTime dateTo);

        List<AnalyticsItemDto> GetOrdersByTailors(DateTime dateFrom, DateTime dateTo);

        List<AnalyticsItemDto> GetPopularModels(DateTime dateFrom, DateTime dateTo);

        List<AnalyticsItemDto> GetPopularFabrics(DateTime dateFrom, DateTime dateTo);

        List<AnalyticsItemDto> GetManufacturersByFabricCount();

        List<AnalyticsItemDto> GetRevenueByModels(DateTime dateFrom, DateTime dateTo);
    }
}