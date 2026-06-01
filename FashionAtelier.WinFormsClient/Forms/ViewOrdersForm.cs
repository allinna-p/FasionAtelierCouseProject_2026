using FashionAtelier.Shared.DTOs;
using FashionAtelier.Shared.Responses;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FashionAtelier.WinFormsClient.Forms
{
    public partial class ViewOrdersForm : Form
    {
        private const string ApiBaseUrl = "http://localhost:5000";
        private static readonly HttpClient httpClient = new HttpClient();

        public ViewOrdersForm()
        {
            InitializeComponent();
        }

        private async void ViewOrdersForm_Load(object sender, EventArgs e)
        {
            await LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync()
        {
            try
            {
                string url = $"{ApiBaseUrl}/api/Admin/orders";

                string json = await httpClient.GetStringAsync(url);

                ApiResponse<List<OrderDto>> response =
                    JsonConvert.DeserializeObject<ApiResponse<List<OrderDto>>>(json);

                if (response == null)
                {
                    MessageBox.Show(
                        "Сервер повернув порожню відповідь.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                if (!response.Success)
                {
                    MessageBox.Show(
                        response.Message,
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
                MessageBox.Show(
                    "Не вдалося підключитися до сервера. Перевірте, чи запущений FashionAtelier.Server.",
                    "Помилка підключення",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завантаження замовлень: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ConfigureOrdersGrid()
        {
            if (dataGridViewOrders.Columns["Id"] != null)
            {
                dataGridViewOrders.Columns["Id"].HeaderText = "ID";
            }

            if (dataGridViewOrders.Columns["ClientId"] != null)
            {
                dataGridViewOrders.Columns["ClientId"].Visible = false;
            }

            if (dataGridViewOrders.Columns["TailorId"] != null)
            {
                dataGridViewOrders.Columns["TailorId"].Visible = false;
            }

            if (dataGridViewOrders.Columns["ModelId"] != null)
            {
                dataGridViewOrders.Columns["ModelId"].Visible = false;
            }

            if (dataGridViewOrders.Columns["FabricId"] != null)
            {
                dataGridViewOrders.Columns["FabricId"].Visible = false;
            }

            if (dataGridViewOrders.Columns["ClientName"] != null)
            {
                dataGridViewOrders.Columns["ClientName"].HeaderText = "Клієнт";
            }

            if (dataGridViewOrders.Columns["TailorName"] != null)
            {
                dataGridViewOrders.Columns["TailorName"].HeaderText = "Закрійник";
            }

            if (dataGridViewOrders.Columns["ModelName"] != null)
            {
                dataGridViewOrders.Columns["ModelName"].HeaderText = "Модель";
            }

            if (dataGridViewOrders.Columns["ModelNumber"] != null)
            {
                dataGridViewOrders.Columns["ModelNumber"].HeaderText = "Номер моделі";
            }

            if (dataGridViewOrders.Columns["FabricName"] != null)
            {
                dataGridViewOrders.Columns["FabricName"].HeaderText = "Тканина";
            }

            if (dataGridViewOrders.Columns["FabricNumber"] != null)
            {
                dataGridViewOrders.Columns["FabricNumber"].HeaderText = "Номер тканини";
            }

            if (dataGridViewOrders.Columns["AcceptedAt"] != null)
            {
                dataGridViewOrders.Columns["AcceptedAt"].HeaderText = "Дата приймання";
            }

            if (dataGridViewOrders.Columns["CompletedAt"] != null)
            {
                dataGridViewOrders.Columns["CompletedAt"].HeaderText = "Дата виконання";
            }

            if (dataGridViewOrders.Columns["Status"] != null)
            {
                dataGridViewOrders.Columns["Status"].HeaderText = "Статус";
            }

            if (dataGridViewOrders.Columns["TotalPrice"] != null)
            {
                dataGridViewOrders.Columns["TotalPrice"].HeaderText = "Сума";
            }

            if (dataGridViewOrders.Columns["FabricConsumption"] != null)
            {
                dataGridViewOrders.Columns["FabricConsumption"].HeaderText = "Витрата тканини, м";
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadOrdersAsync();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}