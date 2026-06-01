

/*using System;
using System.Windows.Forms;
using FashionAtelier.ClientService.Services;

namespace FashionAtelier.WinFormsClient.Forms
{
    public partial class ClientDashboard : Form
    {
        private readonly int _clientId;
        private readonly ClientOrderService _clientOrderService;

        public ClientDashboard(int clientId)
        {
            InitializeComponent();

            _clientId = clientId;
            _clientOrderService = new ClientOrderService();
        }

        private void ClientDashboard_Load(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                var response = _clientOrderService.GetOrdersByClientId(_clientId);

                if (!response.Success)
                {
                    MessageBox.Show(response.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                dataGridViewOrders.Columns.Clear();
                dataGridViewOrders.AutoGenerateColumns = true;
                dataGridViewOrders.DataSource = response.Data;
                dataGridViewOrders.RowHeadersVisible = false;
                dataGridViewOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                ConfigureOrdersGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завантаження замовлень клієнта: {ex.Message}",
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
                dataGridViewOrders.Columns["ClientName"].Visible = false;

            if (dataGridViewOrders.Columns["TailorName"] != null)
                dataGridViewOrders.Columns["TailorName"].HeaderText = "Закрійник";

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

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void btnFittings_Click(object sender, EventArgs e)
        {
            int? orderId = GetSelectedOrderId();

            if (!orderId.HasValue)
                return;

            ClientFittingsViewForm fittingsForm = new ClientFittingsViewForm(orderId.Value);
            fittingsForm.ShowDialog();

            LoadOrders();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            Close();
        }
    }
}*/


using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using FashionAtelier.Shared.DTOs;
using FashionAtelier.Shared.Responses;

namespace FashionAtelier.WinFormsClient.Forms
{
    public partial class ClientDashboard : Form
    {
        private readonly int _clientId;

        private const string ApiBaseUrl = "http://localhost:5000";
        private static readonly HttpClient httpClient = new HttpClient();

        public ClientDashboard(int clientId)
        {
            InitializeComponent();
            _clientId = clientId;
        }

        private async void ClientDashboard_Load(object sender, EventArgs e)
        {
            await LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync()
        {
            try
            {
                string url = $"{ApiBaseUrl}/api/Client/orders/{_clientId}";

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
                    $"Помилка завантаження замовлень клієнта: {ex.Message}",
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
                dataGridViewOrders.Columns["ClientName"].Visible = false;

            if (dataGridViewOrders.Columns["TailorName"] != null)
                dataGridViewOrders.Columns["TailorName"].HeaderText = "Закрійник";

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

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadOrdersAsync();
        }

        private async void btnFittings_Click(object sender, EventArgs e)
        {
            int? orderId = GetSelectedOrderId();

            if (!orderId.HasValue)
                return;

            ClientFittingsViewForm fittingsForm = new ClientFittingsViewForm(orderId.Value);
            fittingsForm.ShowDialog();

            await LoadOrdersAsync();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            Close();
        }
    }
}