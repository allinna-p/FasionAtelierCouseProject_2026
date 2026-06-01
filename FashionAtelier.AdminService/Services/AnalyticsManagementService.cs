using System;
using System.Collections.Generic;
using FashionAtelier.Data.Interfaces;
using FashionAtelier.Data.Repositories;
using FashionAtelier.Shared.DTOs;
using FashionAtelier.Shared.Responses;

namespace FashionAtelier.AdminService.Services
{
    public class AnalyticsManagementService
    {
        private readonly IAnalyticsRepository _analyticsRepository;

        public AnalyticsManagementService()
        {
            _analyticsRepository = new AnalyticsRepository();
        }

        public ApiResponse<AnalyticsSummaryDto> GetSummary(DateTime dateFrom, DateTime dateTo)
        {
            string validationMessage = ValidatePeriod(dateFrom, dateTo);

            if (!string.IsNullOrEmpty(validationMessage))
            {
                return ApiResponse<AnalyticsSummaryDto>.Fail(validationMessage);
            }

            return ApiResponse<AnalyticsSummaryDto>.Ok(
                _analyticsRepository.GetSummary(dateFrom, dateTo));
        }

        public ApiResponse<List<AnalyticsItemDto>> GetOrdersByClients(DateTime dateFrom, DateTime dateTo)
        {
            return ApiResponse<List<AnalyticsItemDto>>.Ok(
                _analyticsRepository.GetOrdersByClients(dateFrom, dateTo));
        }

        public ApiResponse<List<AnalyticsItemDto>> GetOrdersByTailors(DateTime dateFrom, DateTime dateTo)
        {
            return ApiResponse<List<AnalyticsItemDto>>.Ok(
                _analyticsRepository.GetOrdersByTailors(dateFrom, dateTo));
        }

        public ApiResponse<List<AnalyticsItemDto>> GetPopularModels(DateTime dateFrom, DateTime dateTo)
        {
            return ApiResponse<List<AnalyticsItemDto>>.Ok(
                _analyticsRepository.GetPopularModels(dateFrom, dateTo));
        }

        public ApiResponse<List<AnalyticsItemDto>> GetPopularFabrics(DateTime dateFrom, DateTime dateTo)
        {
            return ApiResponse<List<AnalyticsItemDto>>.Ok(
                _analyticsRepository.GetPopularFabrics(dateFrom, dateTo));
        }

        public ApiResponse<List<AnalyticsItemDto>> GetManufacturersByFabricCount()
        {
            return ApiResponse<List<AnalyticsItemDto>>.Ok(
                _analyticsRepository.GetManufacturersByFabricCount());
        }

        public ApiResponse<List<AnalyticsItemDto>> GetRevenueByModels(DateTime dateFrom, DateTime dateTo)
        {
            return ApiResponse<List<AnalyticsItemDto>>.Ok(
                _analyticsRepository.GetRevenueByModels(dateFrom, dateTo));
        }

        private string ValidatePeriod(DateTime dateFrom, DateTime dateTo)
        {
            if (dateFrom > dateTo)
            {
                return "Початкова дата не може бути більшою за кінцеву.";
            }

            return string.Empty;
        }
    }
}