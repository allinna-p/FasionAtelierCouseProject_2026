using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FashionAtelier.WinFormsClient.Forms
{
    public partial class CreateOrderForm : Form
    {
        private const string ApiBaseUrl = "http://localhost:5000";
        private static readonly HttpClient httpClient = new HttpClient();

        public CreateOrderForm()
        {
            InitializeComponent();
        }

        private async void CreateOrderForm_Load(object sender, EventArgs e)
        {
            await LoadClientsAsync();
            await LoadTailorsAsync();
            await LoadModelsAsync();
            await LoadFabricsAsync();
        }

        private async Task LoadClientsAsync()
        {
            try
            {
                string json = await httpClient.GetStringAsync($"{ApiBaseUrl}/api/Admin/clients");

                ApiResponse<List<AdminClientItem>> response =
                    JsonConvert.DeserializeObject<ApiResponse<List<AdminClientItem>>>(json);

                if (response == null || !response.Success)
                {
                    MessageBox.Show(
                        response?.Message ?? "Помилка завантаження клієнтів.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                comboBoxClients.DataSource = response.Data;
                comboBoxClients.DisplayMember = "FullName";
                comboBoxClients.ValueMember = "Id";
                comboBoxClients.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завантаження клієнтів: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task LoadTailorsAsync()
        {
            try
            {
                string json = await httpClient.GetStringAsync($"{ApiBaseUrl}/api/Admin/tailors");

                ApiResponse<List<AdminTailorItem>> response =
                    JsonConvert.DeserializeObject<ApiResponse<List<AdminTailorItem>>>(json);

                if (response == null || !response.Success)
                {
                    MessageBox.Show(
                        response?.Message ?? "Помилка завантаження закрійників.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                comboBoxTailors.DataSource = response.Data;
                comboBoxTailors.DisplayMember = "FullName";
                comboBoxTailors.ValueMember = "Id";
                comboBoxTailors.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завантаження закрійників: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task LoadModelsAsync()
        {
            try
            {
                string json = await httpClient.GetStringAsync($"{ApiBaseUrl}/api/Admin/models");

                ApiResponse<List<AdminModelItem>> response =
                    JsonConvert.DeserializeObject<ApiResponse<List<AdminModelItem>>>(json);

                if (response == null || !response.Success)
                {
                    MessageBox.Show(
                        response?.Message ?? "Помилка завантаження моделей.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                comboBoxModels.DataSource = response.Data;
                comboBoxModels.DisplayMember = "Name";
                comboBoxModels.ValueMember = "Id";
                comboBoxModels.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завантаження моделей: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task LoadFabricsAsync()
        {
            try
            {
                string json = await httpClient.GetStringAsync($"{ApiBaseUrl}/api/Admin/fabrics");

                ApiResponse<List<AdminFabricItem>> response =
                    JsonConvert.DeserializeObject<ApiResponse<List<AdminFabricItem>>>(json);

                if (response == null || !response.Success)
                {
                    MessageBox.Show(
                        response?.Message ?? "Помилка завантаження тканин.",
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
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка завантаження тканин: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnCreateOrder_Click(object sender, EventArgs e)
        {
            await CreateOrderAsync();
        }

        private async Task CreateOrderAsync()
        {
            try
            {
                if (comboBoxClients.SelectedValue == null)
                {
                    MessageBox.Show("Оберіть клієнта.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (comboBoxTailors.SelectedValue == null)
                {
                    MessageBox.Show("Оберіть закрійника.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (comboBoxModels.SelectedValue == null)
                {
                    MessageBox.Show("Оберіть модель.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (comboBoxFabrics.SelectedValue == null)
                {
                    MessageBox.Show("Оберіть тканину.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var request = new CreateOrderRequest
                {
                    ClientId = Convert.ToInt32(comboBoxClients.SelectedValue),
                    TailorId = Convert.ToInt32(comboBoxTailors.SelectedValue),
                    ModelId = Convert.ToInt32(comboBoxModels.SelectedValue),
                    FabricId = Convert.ToInt32(comboBoxFabrics.SelectedValue),
                    AcceptedAt = DateTime.Now
                };

                string requestJson = JsonConvert.SerializeObject(request);

                using (StringContent content = new StringContent(requestJson, Encoding.UTF8, "application/json"))
                {
                    HttpResponseMessage httpResponse =
                        await httpClient.PostAsync($"{ApiBaseUrl}/api/Admin/orders", content);

                    string responseJson = await httpResponse.Content.ReadAsStringAsync();

                    CreateOrderResponse response =
                        JsonConvert.DeserializeObject<CreateOrderResponse>(responseJson);

                    if (response == null)
                    {
                        MessageBox.Show(
                            "Сервер повернув порожню відповідь.",
                            "Помилка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }

                    MessageBox.Show(
                        response.Message,
                        response.Success ? "Успіх" : "Помилка",
                        MessageBoxButtons.OK,
                        response.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                    if (response.Success)
                    {
                        Close();
                    }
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
                    $"Помилка створення замовлення: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private class ApiResponse<T>
        {
            public bool Success { get; set; }
            public string Message { get; set; } = string.Empty;
            public T Data { get; set; }
        }

        private class AdminClientItem
        {
            public int Id { get; set; }
            public string FullName { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
        }

        private class AdminTailorItem
        {
            public int Id { get; set; }
            public string FullName { get; set; } = string.Empty;
        }

        private class AdminModelItem
        {
            public int Id { get; set; }
            public string ModelNumber { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public decimal FabricConsumption { get; set; }
            public decimal SewingPrice { get; set; }
        }

        private class AdminFabricItem
        {
            public int Id { get; set; }
            public string FabricNumber { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public decimal Width { get; set; }
            public decimal PricePerMeter { get; set; }
            public string Color { get; set; } = string.Empty;
        }

        private class CreateOrderRequest
        {
            public int ClientId { get; set; }
            public int TailorId { get; set; }
            public int ModelId { get; set; }
            public int FabricId { get; set; }
            public DateTime AcceptedAt { get; set; }
        }

        private class CreateOrderResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; } = string.Empty;
            public int OrderId { get; set; }
            public decimal TotalPrice { get; set; }
            public decimal FabricConsumption { get; set; }
        }
    }
}