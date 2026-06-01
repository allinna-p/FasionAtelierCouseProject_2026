using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using FashionAtelier.Shared.DTOs;

namespace FashionAtelier.WinFormsClient.Forms
{
    public partial class AnalyticsForm : Form
    {
        private const string ApiBaseUrl = "http://localhost:5000";
        private static readonly HttpClient httpClient = new HttpClient();

        public AnalyticsForm()
        {
            InitializeComponent();
        }

        private async void AnalyticsForm_Load(object sender, EventArgs e)
        {
            dateTimePickerFrom.Value = DateTime.Now.AddMonths(-1);
            dateTimePickerTo.Value = DateTime.Now;

            await LoadAnalyticsAsync();
        }

        private async void btnLoadAnalytics_Click(object sender, EventArgs e)
        {
            await LoadAnalyticsAsync();
        }

        private async Task LoadAnalyticsAsync()
        {
            DateTime dateFrom = dateTimePickerFrom.Value.Date;
            DateTime dateTo = dateTimePickerTo.Value.Date;

            await LoadSummaryAsync(dateFrom, dateTo);
            await LoadOrdersByClientsAsync(dateFrom, dateTo);
            await LoadOrdersByTailorsAsync(dateFrom, dateTo);
            await LoadPopularModelsAsync(dateFrom, dateTo);
            await LoadPopularFabricsAsync(dateFrom, dateTo);
            await LoadManufacturersAsync();
        }

        private string BuildDateQuery(DateTime dateFrom, DateTime dateTo)
        {
            return $"dateFrom={dateFrom:yyyy-MM-dd}&dateTo={dateTo:yyyy-MM-dd}";
        }

        private async Task LoadSummaryAsync(DateTime dateFrom, DateTime dateTo)
        {
            try
            {
                string query = BuildDateQuery(dateFrom, dateTo);
                string json = await httpClient.GetStringAsync($"{ApiBaseUrl}/api/Analytics/summary?{query}");

                ApiResponse<AnalyticsSummaryDto> response =
                    JsonConvert.DeserializeObject<ApiResponse<AnalyticsSummaryDto>>(json);

                if (response == null || !response.Success)
                {
                    MessageBox.Show(
                        response?.Message ?? "Помилка завантаження зведеної аналітики.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                AnalyticsSummaryDto summary = response.Data;

                lblOrdersCountValue.Text = summary.OrdersCount.ToString();
                lblRevenueValue.Text = summary.Revenue.ToString("0.00") + " грн";
                lblTopTailorValue.Text = string.IsNullOrWhiteSpace(summary.MostLoadedTailor) ? "-" : summary.MostLoadedTailor;
                lblTopModelValue.Text = string.IsNullOrWhiteSpace(summary.MostPopularModel) ? "-" : summary.MostPopularModel;
                lblTopFabricValue.Text = string.IsNullOrWhiteSpace(summary.MostPopularFabric) ? "-" : summary.MostPopularFabric;
                lblTopManufacturerValue.Text = string.IsNullOrWhiteSpace(summary.TopManufacturer) ? "-" : summary.TopManufacturer;
            }
            catch (HttpRequestException)
            {
                ShowConnectionError();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завантаження зведеної аналітики: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task LoadOrdersByClientsAsync(DateTime dateFrom, DateTime dateTo)
        {
            try
            {
                List<AnalyticsItemDto> items = await GetAnalyticsItemsAsync(
                    $"api/Analytics/orders-by-clients?{BuildDateQuery(dateFrom, dateTo)}");

                dataGridViewAnalytics.DataSource = items;
                ConfigureGrid();

                FillChart(chartClients, items, "Замовлення за клієнтами", SeriesChartType.Column);
            }
            catch (HttpRequestException)
            {
                ShowConnectionError();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завантаження аналітики за клієнтами: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task LoadOrdersByTailorsAsync(DateTime dateFrom, DateTime dateTo)
        {
            try
            {
                List<AnalyticsItemDto> items = await GetAnalyticsItemsAsync(
                    $"api/Analytics/orders-by-tailors?{BuildDateQuery(dateFrom, dateTo)}");

                FillChart(chartTailors, items, "Замовлення за закрійниками", SeriesChartType.Column);
            }
            catch (HttpRequestException)
            {
                ShowConnectionError();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завантаження аналітики за закрійниками: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task LoadPopularModelsAsync(DateTime dateFrom, DateTime dateTo)
        {
            try
            {
                List<AnalyticsItemDto> items = await GetAnalyticsItemsAsync(
                    $"api/Analytics/popular-models?{BuildDateQuery(dateFrom, dateTo)}");

                FillChart(chartModels, items, "Популярні моделі", SeriesChartType.Pie);
            }
            catch (HttpRequestException)
            {
                ShowConnectionError();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завантаження популярних моделей: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task LoadPopularFabricsAsync(DateTime dateFrom, DateTime dateTo)
        {
            try
            {
                List<AnalyticsItemDto> items = await GetAnalyticsItemsAsync(
                    $"api/Analytics/popular-fabrics?{BuildDateQuery(dateFrom, dateTo)}");

                FillChart(chartFabrics, items, "Популярні тканини", SeriesChartType.Pie);
            }
            catch (HttpRequestException)
            {
                ShowConnectionError();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завантаження популярних тканин: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task LoadManufacturersAsync()
        {
            try
            {
                List<AnalyticsItemDto> items = await GetAnalyticsItemsAsync(
                    "api/Analytics/manufacturers");

                FillChart(chartManufacturers, items, "Виробники за кількістю тканин", SeriesChartType.Column);
            }
            catch (HttpRequestException)
            {
                ShowConnectionError();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завантаження аналітики виробників: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task<List<AnalyticsItemDto>> GetAnalyticsItemsAsync(string endpoint)
        {
            string json = await httpClient.GetStringAsync($"{ApiBaseUrl}/{endpoint}");

            ApiResponse<List<AnalyticsItemDto>> response =
                JsonConvert.DeserializeObject<ApiResponse<List<AnalyticsItemDto>>>(json);

            if (response == null)
            {
                throw new Exception("Сервер повернув порожню відповідь.");
            }

            if (!response.Success)
            {
                throw new Exception(response.Message);
            }

            return response.Data ?? new List<AnalyticsItemDto>();
        }

        private void FillChart(
            Chart chart,
            List<AnalyticsItemDto> items,
            string title,
            SeriesChartType chartType)
        {
            chart.Series.Clear();
            chart.Titles.Clear();
            chart.ChartAreas.Clear();

            chart.Titles.Add(title);
            chart.ChartAreas.Add(new ChartArea("MainArea"));

            Series series = new Series(title)
            {
                ChartType = chartType,
                ChartArea = "MainArea",
                IsValueShownAsLabel = true
            };

            series.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);

            foreach (AnalyticsItemDto item in items)
            {
                int pointIndex = series.Points.AddXY(item.Name, item.Count);

                series.Points[pointIndex].Label = $"{item.Name}: {item.Count}";
                series.Points[pointIndex].LegendText = item.Name;
            }

            chart.Series.Add(series);
        }

        private void ConfigureGrid()
        {
            dataGridViewAnalytics.RowHeadersVisible = false;
            dataGridViewAnalytics.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dataGridViewAnalytics.Columns["Name"] != null)
            {
                dataGridViewAnalytics.Columns["Name"].HeaderText = "Назва";
            }

            if (dataGridViewAnalytics.Columns["Count"] != null)
            {
                dataGridViewAnalytics.Columns["Count"].HeaderText = "Кількість";
            }

            if (dataGridViewAnalytics.Columns["Amount"] != null)
            {
                dataGridViewAnalytics.Columns["Amount"].HeaderText = "Сума";
            }
        }

        private void ShowConnectionError()
        {
            MessageBox.Show(
                "Не вдалося підключитися до сервера. Перевірте, чи запущений FashionAtelier.Server.",
                "Помилка підключення",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AnalyticsForm_Load_1(object sender, EventArgs e)
        {
        }

        private class ApiResponse<T>
        {
            public bool Success { get; set; }
            public string Message { get; set; } = string.Empty;
            public T Data { get; set; }
        }
    }
}