using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using FashionAtelier.Shared.DTOs;

namespace FashionAtelier.WinFormsClient.Forms
{
    public partial class TailorDashboard : Form
    {
        private const string ApiBaseUrl = "http://localhost:5000";
        private static readonly HttpClient httpClient = new HttpClient();

        private readonly int _tailorId;

        public TailorDashboard(int tailorId)
        {
            InitializeComponent();

            _tailorId = tailorId;
        }

        private async void TailorDashboard_Load(object sender, EventArgs e)
        {
            await LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync()
        {
            try
            {
                string json = await httpClient.GetStringAsync($"{ApiBaseUrl}/api/Tailor/orders/{_tailorId}");

                ApiResponse<List<OrderDto>> response =
                    JsonConvert.DeserializeObject<ApiResponse<List<OrderDto>>>(json);

                if (response == null || !response.Success)
                {
                    MessageBox.Show(
                        response?.Message ?? "Помилка завантаження замовлень закрійника.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                dataGridViewOrders.Columns.Clear();
                dataGridViewOrders.AutoGenerateColumns = true;
                dataGridViewOrders.DataSource = response.Data;
                dataGridViewOrders.RowHeadersVisible = false;
                dataGridViewOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                ConfigureOrdersGrid();
            }
            catch (HttpRequestException)
            {
                ShowConnectionError();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завантаження замовлень закрійника: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ConfigureOrdersGrid()
        {
            if (dataGridViewOrders.Columns["Id"] != null)
                dataGridViewOrders.Columns["Id"].HeaderText = "ID";

            if (dataGridViewOrders.Columns["ClientId"] != null)
                dataGridViewOrders.Columns["ClientId"].Visible = false;

            if (dataGridViewOrders.Columns["TailorId"] != null)
                dataGridViewOrders.Columns["TailorId"].Visible = false;

            if (dataGridViewOrders.Columns["ModelId"] != null)
                dataGridViewOrders.Columns["ModelId"].Visible = false;

            if (dataGridViewOrders.Columns["FabricId"] != null)
                dataGridViewOrders.Columns["FabricId"].Visible = false;

            if (dataGridViewOrders.Columns["ClientName"] != null)
                dataGridViewOrders.Columns["ClientName"].HeaderText = "Клієнт";

            if (dataGridViewOrders.Columns["TailorName"] != null)
                dataGridViewOrders.Columns["TailorName"].Visible = false;

            if (dataGridViewOrders.Columns["ModelName"] != null)
                dataGridViewOrders.Columns["ModelName"].HeaderText = "Модель";

            if (dataGridViewOrders.Columns["ModelNumber"] != null)
                dataGridViewOrders.Columns["ModelNumber"].HeaderText = "Номер моделі";

            if (dataGridViewOrders.Columns["FabricName"] != null)
                dataGridViewOrders.Columns["FabricName"].HeaderText = "Тканина";

            if (dataGridViewOrders.Columns["FabricNumber"] != null)
                dataGridViewOrders.Columns["FabricNumber"].HeaderText = "Номер тканини";

            if (dataGridViewOrders.Columns["AcceptedAt"] != null)
                dataGridViewOrders.Columns["AcceptedAt"].HeaderText = "Дата приймання";

            if (dataGridViewOrders.Columns["CompletedAt"] != null)
                dataGridViewOrders.Columns["CompletedAt"].HeaderText = "Дата виконання";

            if (dataGridViewOrders.Columns["Status"] != null)
                dataGridViewOrders.Columns["Status"].HeaderText = "Статус";

            if (dataGridViewOrders.Columns["TotalPrice"] != null)
                dataGridViewOrders.Columns["TotalPrice"].HeaderText = "Сума";

            if (dataGridViewOrders.Columns["FabricConsumption"] != null)
                dataGridViewOrders.Columns["FabricConsumption"].HeaderText = "Витрата тканини, м";
        }

        private int? GetSelectedOrderId()
        {
            if (dataGridViewOrders.CurrentRow == null)
            {
                MessageBox.Show(
                    "Оберіть замовлення.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return null;
            }

            return Convert.ToInt32(dataGridViewOrders.CurrentRow.Cells["Id"].Value);
        }

        private string GetSelectedOrderStatus()
        {
            if (dataGridViewOrders.CurrentRow == null)
                return string.Empty;

            return dataGridViewOrders.CurrentRow.Cells["Status"].Value?.ToString() ?? string.Empty;
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadOrdersAsync();
        }

        private async void btnStartOrder_Click(object sender, EventArgs e)
        {
            int? orderId = GetSelectedOrderId();

            if (!orderId.HasValue)
                return;

            string status = GetSelectedOrderStatus();

            if (status == "InProgress")
            {
                MessageBox.Show(
                    "Це замовлення вже в роботі.",
                    "Інформація",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            if (status == "Completed")
            {
                MessageBox.Show(
                    "Виконане замовлення не можна взяти в роботу.",
                    "Інформація",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            await StartOrderAsync(orderId.Value);
        }

        private async Task StartOrderAsync(int orderId)
        {
            try
            {
                HttpResponseMessage httpResponse =
                    await httpClient.PutAsync($"{ApiBaseUrl}/api/Tailor/orders/{orderId}/start", null);

                string responseJson = await httpResponse.Content.ReadAsStringAsync();

                ApiResponse<string> response =
                    JsonConvert.DeserializeObject<ApiResponse<string>>(responseJson);

                if (response == null)
                {
                    MessageBox.Show(
                        "Сервер повернув порожню відповідь.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                ShowApiResponseMessage(response);

                if (response.Success)
                    await LoadOrdersAsync();
            }
            catch (HttpRequestException)
            {
                ShowConnectionError();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка зміни статусу замовлення: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnFittings_Click(object sender, EventArgs e)
        {
            int? orderId = GetSelectedOrderId();

            if (!orderId.HasValue)
                return;

            FittingsForm fittingsForm = new FittingsForm(orderId.Value);
            fittingsForm.ShowDialog();

            await LoadOrdersAsync();
        }

        private async void btnCompleteOrder_Click(object sender, EventArgs e)
        {
            int? orderId = GetSelectedOrderId();

            if (!orderId.HasValue)
                return;

            string status = GetSelectedOrderStatus();

            if (status == "Completed")
            {
                MessageBox.Show(
                    "Це замовлення вже виконане.",
                    "Інформація",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            await CompleteOrderAsync(orderId.Value);
        }

        private async Task CompleteOrderAsync(int orderId)
        {
            try
            {
                HttpResponseMessage httpResponse =
                    await httpClient.PutAsync($"{ApiBaseUrl}/api/Tailor/orders/{orderId}/complete", null);

                string responseJson = await httpResponse.Content.ReadAsStringAsync();

                ApiResponse<string> response =
                    JsonConvert.DeserializeObject<ApiResponse<string>>(responseJson);

                if (response == null)
                {
                    MessageBox.Show(
                        "Сервер повернув порожню відповідь.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                ShowApiResponseMessage(response);

                if (response.Success)
                    await LoadOrdersAsync();
            }
            catch (HttpRequestException)
            {
                ShowConnectionError();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завершення замовлення: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ShowApiResponseMessage(ApiResponse<string> response)
        {
            string message = !string.IsNullOrWhiteSpace(response.Message)
                ? response.Message
                : response.Data;

            MessageBox.Show(
                message,
                response.Success ? "Успіх" : "Помилка",
                MessageBoxButtons.OK,
                response.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }

        private void ShowConnectionError()
        {
            MessageBox.Show(
                "Не вдалося підключитися до сервера. Перевірте, чи запущений FashionAtelier.Server.",
                "Помилка підключення",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            Close();
        }

        private class ApiResponse<T>
        {
            public bool Success { get; set; }
            public string Message { get; set; } = string.Empty;
            public T Data { get; set; }
        }
    }
}