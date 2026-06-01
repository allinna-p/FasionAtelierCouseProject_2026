using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FashionAtelier.Shared.DTOs;

namespace FashionAtelier.WinFormsClient.Forms
{
    public partial class ManageStockForm : Form
    {
        private const string ApiBaseUrl = "http://localhost:5000";
        private static readonly HttpClient httpClient = new HttpClient();

        public ManageStockForm()
        {
            InitializeComponent();
        }

        private async void ManageStockForm_Load(object sender, EventArgs e)
        {
            await LoadStockBalancesAsync();
            await LoadTransactionsAsync();
            await LoadFabricComboBoxAsync();
        }

        private async Task LoadStockBalancesAsync()
        {
            try
            {
                string json = await httpClient.GetStringAsync($"{ApiBaseUrl}/api/Admin/stock");

                ApiResponse<List<FabricDto>> response =
                    JsonConvert.DeserializeObject<ApiResponse<List<FabricDto>>>(json);

                if (response == null || !response.Success)
                {
                    MessageBox.Show(
                        response?.Message ?? "Помилка завантаження залишків складу.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                dataGridViewStock.Columns.Clear();
                dataGridViewStock.AutoGenerateColumns = true;
                dataGridViewStock.DataSource = response.Data;
                dataGridViewStock.RowHeadersVisible = false;
                dataGridViewStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                ConfigureStockGridColumns();
            }
            catch (HttpRequestException)
            {
                ShowConnectionError();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завантаження залишків: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ConfigureStockGridColumns()
        {
            if (dataGridViewStock.Columns["Id"] != null)
                dataGridViewStock.Columns["Id"].Visible = false;

            if (dataGridViewStock.Columns["ManufacturerId"] != null)
                dataGridViewStock.Columns["ManufacturerId"].Visible = false;

            if (dataGridViewStock.Columns["FabricNumber"] != null)
                dataGridViewStock.Columns["FabricNumber"].HeaderText = "Номер";

            if (dataGridViewStock.Columns["Name"] != null)
                dataGridViewStock.Columns["Name"].HeaderText = "Тканина";

            if (dataGridViewStock.Columns["ManufacturerName"] != null)
                dataGridViewStock.Columns["ManufacturerName"].HeaderText = "Виробник";

            if (dataGridViewStock.Columns["Width"] != null)
                dataGridViewStock.Columns["Width"].HeaderText = "Ширина";

            if (dataGridViewStock.Columns["PricePerMeter"] != null)
                dataGridViewStock.Columns["PricePerMeter"].HeaderText = "Ціна за метр";

            if (dataGridViewStock.Columns["Color"] != null)
                dataGridViewStock.Columns["Color"].HeaderText = "Колір";

            if (dataGridViewStock.Columns["StockMeters"] != null)
                dataGridViewStock.Columns["StockMeters"].HeaderText = "Залишок, м";
        }

        private async Task LoadTransactionsAsync()
        {
            try
            {
                string json = await httpClient.GetStringAsync($"{ApiBaseUrl}/api/Admin/stock/transactions");

                ApiResponse<List<StockTransactionDto>> response =
                    JsonConvert.DeserializeObject<ApiResponse<List<StockTransactionDto>>>(json);

                if (response == null || !response.Success)
                {
                    MessageBox.Show(
                        response?.Message ?? "Помилка завантаження руху складу.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                dataGridViewTransactions.Columns.Clear();
                dataGridViewTransactions.AutoGenerateColumns = true;
                dataGridViewTransactions.DataSource = response.Data;
                dataGridViewTransactions.RowHeadersVisible = false;
                dataGridViewTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                ConfigureTransactionsGridColumns();
            }
            catch (HttpRequestException)
            {
                ShowConnectionError();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завантаження руху складу: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ConfigureTransactionsGridColumns()
        {
            if (dataGridViewTransactions.Columns["Id"] != null)
                dataGridViewTransactions.Columns["Id"].Visible = false;

            if (dataGridViewTransactions.Columns["FabricId"] != null)
                dataGridViewTransactions.Columns["FabricId"].Visible = false;

            if (dataGridViewTransactions.Columns["FabricNumber"] != null)
                dataGridViewTransactions.Columns["FabricNumber"].HeaderText = "Номер тканини";

            if (dataGridViewTransactions.Columns["FabricName"] != null)
                dataGridViewTransactions.Columns["FabricName"].HeaderText = "Тканина";

            if (dataGridViewTransactions.Columns["Quantity"] != null)
                dataGridViewTransactions.Columns["Quantity"].HeaderText = "Кількість, м";

            if (dataGridViewTransactions.Columns["TransactionType"] != null)
                dataGridViewTransactions.Columns["TransactionType"].HeaderText = "Тип операції";

            if (dataGridViewTransactions.Columns["Reason"] != null)
                dataGridViewTransactions.Columns["Reason"].HeaderText = "Причина";

            if (dataGridViewTransactions.Columns["CreatedAt"] != null)
                dataGridViewTransactions.Columns["CreatedAt"].HeaderText = "Дата";
        }

        private async Task LoadFabricComboBoxAsync()
        {
            try
            {
                string json = await httpClient.GetStringAsync($"{ApiBaseUrl}/api/Admin/stock");

                ApiResponse<List<FabricDto>> response =
                    JsonConvert.DeserializeObject<ApiResponse<List<FabricDto>>>(json);

                if (response == null || !response.Success)
                {
                    MessageBox.Show(
                        response?.Message ?? "Помилка завантаження списку тканин.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                comboBoxFabrics.DataSource = response.Data;
                comboBoxFabrics.DisplayMember = "Name";
                comboBoxFabrics.ValueMember = "Id";
                comboBoxFabrics.SelectedIndex = -1;
            }
            catch (HttpRequestException)
            {
                ShowConnectionError();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завантаження списку тканин: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnAddIncome_Click(object sender, EventArgs e)
        {
            await AddIncomeAsync();
        }

        private async Task AddIncomeAsync()
        {
            try
            {
                if (comboBoxFabrics.SelectedValue == null)
                {
                    MessageBox.Show(
                        "Оберіть тканину.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtQuantity.Text.Trim(), out decimal quantity))
                {
                    MessageBox.Show(
                        "Кількість метрів має бути числом.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                string reason = string.IsNullOrWhiteSpace(txtReason.Text)
                    ? "Поповнення складу"
                    : txtReason.Text.Trim();

                var request = new AddStockIncomeRequest
                {
                    FabricId = Convert.ToInt32(comboBoxFabrics.SelectedValue),
                    Quantity = quantity,
                    Reason = reason
                };

                string requestJson = JsonConvert.SerializeObject(request);

                using (StringContent content = new StringContent(requestJson, Encoding.UTF8, "application/json"))
                {
                    HttpResponseMessage httpResponse =
                        await httpClient.PostAsync($"{ApiBaseUrl}/api/Admin/stock/income", content);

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

                    string message = !string.IsNullOrWhiteSpace(response.Message)
                    ? response.Message
    :               response.Data;

                    MessageBox.Show(
                        message,
                        response.Success ? "Успіх" : "Помилка",
                        MessageBoxButtons.OK,
                        response.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                    if (response.Success)
                    {
                        txtQuantity.Clear();
                        txtReason.Clear();
                        comboBoxFabrics.SelectedIndex = -1;

                        await LoadStockBalancesAsync();
                        await LoadTransactionsAsync();
                        await LoadFabricComboBoxAsync();
                    }
                }
            }
            catch (HttpRequestException)
            {
                ShowConnectionError();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка поповнення складу: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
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

        private class ApiResponse<T>
        {
            public bool Success { get; set; }
            public string Message { get; set; } = string.Empty;
            public T Data { get; set; }
        }

        private class AddStockIncomeRequest
        {
            public int FabricId { get; set; }
            public decimal Quantity { get; set; }
            public string Reason { get; set; } = string.Empty;
        }
    }
}