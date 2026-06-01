/*using System;
using System.Windows.Forms;
using FashionAtelier.AdminService.Services;

namespace FashionAtelier.WinFormsClient.Forms
{
    public partial class FittingsForm : Form
    {
        private readonly int _orderId;
        private readonly FittingManagementService _fittingService;

        public FittingsForm(int orderId)
        {
            InitializeComponent();

            _orderId = orderId;
            _fittingService = new FittingManagementService();
        }

        private void FittingsForm_Load(object sender, EventArgs e)
        {
            lblOrderInfo.Text = $"Примірки для замовлення №{_orderId}";
            dateTimePickerFitting.Value = DateTime.Now;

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

                ConfigureFittingsGrid();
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

        private void ConfigureFittingsGrid()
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
                dataGridViewFittings.Columns["ClientName"].HeaderText = "Клієнт";

            if (dataGridViewFittings.Columns["ModelName"] != null)
                dataGridViewFittings.Columns["ModelName"].HeaderText = "Модель";
        }

        private void btnAddFitting_Click(object sender, EventArgs e)
        {
            try
            {
                var response = _fittingService.AddFitting(
                    _orderId,
                    dateTimePickerFitting.Value,
                    txtNotes.Text.Trim());

                MessageBox.Show(
                    response.Message,
                    response.Success ? "Успіх" : "Помилка",
                    MessageBoxButtons.OK,
                    response.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                if (response.Success)
                {
                    txtNotes.Clear();
                    dateTimePickerFitting.Value = DateTime.Now;
                    LoadFittings();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка додавання примірки: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}*/


using FashionAtelier.Shared.DTOs;
using FashionAtelier.Shared.Responses;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FashionAtelier.WinFormsClient.Forms
{
    public partial class FittingsForm : Form
    {
        private readonly int _orderId;

        private const string ApiBaseUrl = "http://localhost:5000";
        private static readonly HttpClient httpClient = new HttpClient();

        public FittingsForm(int orderId)
        {
            InitializeComponent();
            _orderId = orderId;
        }

        private async void FittingsForm_Load(object sender, EventArgs e)
        {
            lblOrderInfo.Text = $"Примірки для замовлення №{_orderId}";
            dateTimePickerFitting.Value = DateTime.Now;

            await LoadFittingsAsync();
        }

        private async Task LoadFittingsAsync()
        {
            try
            {
                string url = $"{ApiBaseUrl}/api/Tailor/fittings/{_orderId}";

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

                ConfigureFittingsGrid();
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

        private void ConfigureFittingsGrid()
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
                dataGridViewFittings.Columns["ClientName"].HeaderText = "Клієнт";

            if (dataGridViewFittings.Columns["ModelName"] != null)
                dataGridViewFittings.Columns["ModelName"].HeaderText = "Модель";
        }

        private async void btnAddFitting_Click(object sender, EventArgs e)
        {
            await AddFittingAsync();
        }

        private async Task AddFittingAsync()
        {
            try
            {
                var request = new CreateFittingRequest
                {
                    OrderId = _orderId,
                    FittingDate = dateTimePickerFitting.Value,
                    Notes = txtNotes.Text.Trim()
                };

                string json = JsonConvert.SerializeObject(request);

                using (StringContent content = new StringContent(json, Encoding.UTF8, "application/json"))
                {
                    string url = $"{ApiBaseUrl}/api/Tailor/fittings";

                    HttpResponseMessage httpResponse = await httpClient.PostAsync(url, content);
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

                    if (!response.Success)
                    {
                        MessageBox.Show(
                            response.Message,
                            "Помилка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    MessageBox.Show(
                        response.Message,
                        "Успіх",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    txtNotes.Clear();
                    dateTimePickerFitting.Value = DateTime.Now;

                    await LoadFittingsAsync();
                }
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
                    $"Помилка додавання примірки: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private class CreateFittingRequest
        {
            public int OrderId { get; set; }
            public DateTime FittingDate { get; set; }
            public string Notes { get; set; } = string.Empty;
        }
    }
}