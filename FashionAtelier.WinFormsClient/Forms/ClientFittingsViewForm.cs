
/*using System;
using System.Windows.Forms;
using FashionAtelier.AdminService.Services;

namespace FashionAtelier.WinFormsClient.Forms
{
    public partial class ClientFittingsViewForm : Form
    {
        private readonly int _orderId;
        private readonly FittingManagementService _fittingService;

        public ClientFittingsViewForm(int orderId)
        {
            InitializeComponent();

            _orderId = orderId;
            _fittingService = new FittingManagementService();
        }

        private void ClientFittingsViewForm_Load(object sender, EventArgs e)
        {
            lblOrderInfo.Text = $"Примірки для замовлення №{_orderId}";
            LoadFittings();
        }

        private void LoadFittings()
        {
            try
            {
                var response = _fittingService.GetFittingsByOrderId(_orderId);

                if (!response.Success)
                {
                    MessageBox.Show(response.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                dataGridViewFittings.Columns.Clear();
                dataGridViewFittings.AutoGenerateColumns = true;
                dataGridViewFittings.DataSource = response.Data;
                dataGridViewFittings.RowHeadersVisible = false;
                dataGridViewFittings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                ConfigureGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завантаження примірок: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ConfigureGrid()
        {
            if (dataGridViewFittings.Columns["Id"] != null)
                dataGridViewFittings.Columns["Id"].Visible = false;

            if (dataGridViewFittings.Columns["OrderId"] != null)
                dataGridViewFittings.Columns["OrderId"].Visible = false;

            if (dataGridViewFittings.Columns["FittingNumber"] != null)
                dataGridViewFittings.Columns["FittingNumber"].HeaderText = "№ примірки";

            if (dataGridViewFittings.Columns["FittingDate"] != null)
                dataGridViewFittings.Columns["FittingDate"].HeaderText = "Дата примірки";

            if (dataGridViewFittings.Columns["Notes"] != null)
                dataGridViewFittings.Columns["Notes"].HeaderText = "Нотатки";

            if (dataGridViewFittings.Columns["ClientName"] != null)
                dataGridViewFittings.Columns["ClientName"].Visible = false;

            if (dataGridViewFittings.Columns["ModelName"] != null)
                dataGridViewFittings.Columns["ModelName"].HeaderText = "Модель";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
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
    public partial class ClientFittingsViewForm : Form
    {
        private readonly int _orderId;

        private const string ApiBaseUrl = "http://localhost:5000";
        private static readonly HttpClient httpClient = new HttpClient();

        public ClientFittingsViewForm(int orderId)
        {
            InitializeComponent();
            _orderId = orderId;
        }

        private async void ClientFittingsViewForm_Load(object sender, EventArgs e)
        {
            lblOrderInfo.Text = $"Примірки для замовлення №{_orderId}";
            await LoadFittingsAsync();
        }

        private async Task LoadFittingsAsync()
        {
            try
            {
                string url = $"{ApiBaseUrl}/api/Client/fittings/{_orderId}";

                string json = await httpClient.GetStringAsync(url);

                ApiResponse<List<FittingDto>> response =
                    JsonConvert.DeserializeObject<ApiResponse<List<FittingDto>>>(json);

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

                dataGridViewFittings.Columns.Clear();
                dataGridViewFittings.AutoGenerateColumns = true;
                dataGridViewFittings.DataSource = response.Data;
                dataGridViewFittings.RowHeadersVisible = false;
                dataGridViewFittings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                ConfigureGrid();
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
                    $"Помилка завантаження примірок: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ConfigureGrid()
        {
            if (dataGridViewFittings.Columns["Id"] != null)
                dataGridViewFittings.Columns["Id"].Visible = false;

            if (dataGridViewFittings.Columns["OrderId"] != null)
                dataGridViewFittings.Columns["OrderId"].Visible = false;

            if (dataGridViewFittings.Columns["FittingNumber"] != null)
                dataGridViewFittings.Columns["FittingNumber"].HeaderText = "№ примірки";

            if (dataGridViewFittings.Columns["FittingDate"] != null)
                dataGridViewFittings.Columns["FittingDate"].HeaderText = "Дата примірки";

            if (dataGridViewFittings.Columns["Notes"] != null)
                dataGridViewFittings.Columns["Notes"].HeaderText = "Нотатки";

            if (dataGridViewFittings.Columns["ClientName"] != null)
                dataGridViewFittings.Columns["ClientName"].Visible = false;

            if (dataGridViewFittings.Columns["ModelName"] != null)
                dataGridViewFittings.Columns["ModelName"].HeaderText = "Модель";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}