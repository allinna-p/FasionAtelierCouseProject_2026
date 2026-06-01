using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FashionAtelier.WinFormsClient.Forms
{
    public partial class ManageFabricsForm : Form
    {
        private const string ApiBaseUrl = "http://localhost:5000";
        private static readonly HttpClient httpClient = new HttpClient();

        public ManageFabricsForm()
        {
            InitializeComponent();
        }

        private async void ManageFabricsForm_Load(object sender, EventArgs e)
        {
            await LoadManufacturersAsync();
            await LoadFabricsAsync();
        }

        private async Task LoadFabricsAsync()
        {
            try
            {
                string json = await httpClient.GetStringAsync($"{ApiBaseUrl}/api/Admin/fabrics/catalog");

                ApiResponse<List<AdminFabricCatalogItem>> response =
                    JsonConvert.DeserializeObject<ApiResponse<List<AdminFabricCatalogItem>>>(json);

                if (response == null || !response.Success)
                {
                    MessageBox.Show(
                        response?.Message ?? "Помилка завантаження тканин.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                dataGridViewFabrics.Columns.Clear();
                dataGridViewFabrics.AutoGenerateColumns = true;
                dataGridViewFabrics.DataSource = response.Data;
                dataGridViewFabrics.RowHeadersVisible = false;
                dataGridViewFabrics.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                ConfigureFabricGridColumns();
                AddDeleteButton();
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
                    $"Помилка завантаження тканин: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ConfigureFabricGridColumns()
        {
            if (dataGridViewFabrics.Columns["Id"] != null)
                dataGridViewFabrics.Columns["Id"].Visible = false;

            if (dataGridViewFabrics.Columns["ManufacturerId"] != null)
                dataGridViewFabrics.Columns["ManufacturerId"].Visible = false;

            if (dataGridViewFabrics.Columns["FabricNumber"] != null)
                dataGridViewFabrics.Columns["FabricNumber"].HeaderText = "Номер";

            if (dataGridViewFabrics.Columns["Name"] != null)
                dataGridViewFabrics.Columns["Name"].HeaderText = "Назва";

            if (dataGridViewFabrics.Columns["ManufacturerName"] != null)
                dataGridViewFabrics.Columns["ManufacturerName"].HeaderText = "Виробник";

            if (dataGridViewFabrics.Columns["Width"] != null)
                dataGridViewFabrics.Columns["Width"].HeaderText = "Ширина";

            if (dataGridViewFabrics.Columns["PricePerMeter"] != null)
                dataGridViewFabrics.Columns["PricePerMeter"].HeaderText = "Ціна за метр";

            if (dataGridViewFabrics.Columns["Color"] != null)
                dataGridViewFabrics.Columns["Color"].HeaderText = "Колір";
        }

        private void AddDeleteButton()
        {
            if (dataGridViewFabrics.Columns.Contains("DeleteButton"))
                return;

            var deleteButton = new DataGridViewButtonColumn
            {
                Name = "DeleteButton",
                HeaderText = "Видалити",
                Text = "Видалити",
                UseColumnTextForButtonValue = true
            };

            dataGridViewFabrics.Columns.Add(deleteButton);
        }

        private async Task LoadManufacturersAsync()
        {
            try
            {
                string json = await httpClient.GetStringAsync($"{ApiBaseUrl}/api/Admin/manufacturers");

                ApiResponse<List<AdminManufacturerItem>> response =
                    JsonConvert.DeserializeObject<ApiResponse<List<AdminManufacturerItem>>>(json);

                if (response == null || !response.Success)
                {
                    MessageBox.Show(
                        response?.Message ?? "Помилка завантаження виробників.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                comboBoxMakers.DataSource = response.Data;
                comboBoxMakers.DisplayMember = "Name";
                comboBoxMakers.ValueMember = "Id";
                comboBoxMakers.SelectedIndex = -1;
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
                    $"Помилка завантаження виробників: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void dataGridViewFabrics_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dataGridViewFabrics.Columns[e.ColumnIndex].Name != "DeleteButton")
                return;

            int fabricId = Convert.ToInt32(dataGridViewFabrics.Rows[e.RowIndex].Cells["Id"].Value);

            DialogResult confirmResult = MessageBox.Show(
                "Ви впевнені, що хочете видалити цю тканину?",
                "Підтвердження видалення",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmResult == DialogResult.Yes)
            {
                await DeleteFabricAsync(fabricId);
            }
        }

        private async Task DeleteFabricAsync(int fabricId)
        {
            try
            {
                HttpResponseMessage httpResponse =
                    await httpClient.DeleteAsync($"{ApiBaseUrl}/api/Admin/fabrics/{fabricId}");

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

                MessageBox.Show(
                    response.Message,
                    response.Success ? "Успіх" : "Помилка",
                    MessageBoxButtons.OK,
                    response.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                if (response.Success)
                {
                    await LoadFabricsAsync();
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
                    $"Помилка видалення тканини: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnAddFabric_Click(object sender, EventArgs e)
        {
            await AddFabricAsync();
        }

        private async Task AddFabricAsync()
        {
            try
            {
                if (comboBoxMakers.SelectedValue == null)
                {
                    MessageBox.Show(
                        "Будь ласка, оберіть виробника.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtFabricName.Text))
                {
                    MessageBox.Show(
                        "Вкажіть назву тканини.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtFabricWidth.Text.Trim(), out decimal width))
                {
                    MessageBox.Show(
                        "Ширина тканини має бути числом.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtFabricPrice.Text.Trim(), out decimal pricePerMeter))
                {
                    MessageBox.Show(
                        "Ціна за метр має бути числом.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtFabricColor.Text))
                {
                    MessageBox.Show(
                        "Вкажіть колір тканини.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                var request = new CreateFabricRequest
                {
                    FabricNumber = GenerateFabricNumber(),
                    Name = txtFabricName.Text.Trim(),
                    ManufacturerId = Convert.ToInt32(comboBoxMakers.SelectedValue),
                    Width = width,
                    PricePerMeter = pricePerMeter,
                    Color = txtFabricColor.Text.Trim()
                };

                string requestJson = JsonConvert.SerializeObject(request);

                using (StringContent content = new StringContent(requestJson, Encoding.UTF8, "application/json"))
                {
                    HttpResponseMessage httpResponse =
                        await httpClient.PostAsync($"{ApiBaseUrl}/api/Admin/fabrics", content);

                    string responseJson = await httpResponse.Content.ReadAsStringAsync();

                    CreateFabricResponse response =
                        JsonConvert.DeserializeObject<CreateFabricResponse>(responseJson);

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
                        ClearFabricInputs();
                        await LoadFabricsAsync();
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
                    $"Помилка додавання тканини: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnAddMaker_Click(object sender, EventArgs e)
        {
            await AddManufacturerAsync();
        }

        private async Task AddManufacturerAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMakerName.Text))
                {
                    MessageBox.Show(
                        "Вкажіть назву виробника.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtMakerCountry.Text))
                {
                    MessageBox.Show(
                        "Вкажіть країну виробника.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                var request = new CreateManufacturerRequest
                {
                    Name = txtMakerName.Text.Trim(),
                    Country = txtMakerCountry.Text.Trim()
                };

                string requestJson = JsonConvert.SerializeObject(request);

                using (StringContent content = new StringContent(requestJson, Encoding.UTF8, "application/json"))
                {
                    HttpResponseMessage httpResponse =
                        await httpClient.PostAsync($"{ApiBaseUrl}/api/Admin/manufacturers", content);

                    string responseJson = await httpResponse.Content.ReadAsStringAsync();

                    CreateManufacturerResponse response =
                        JsonConvert.DeserializeObject<CreateManufacturerResponse>(responseJson);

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
                        txtMakerName.Clear();
                        txtMakerCountry.Clear();
                        await LoadManufacturersAsync();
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
                    $"Помилка додавання виробника: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private string GenerateFabricNumber()
        {
            return "F-" + DateTime.Now.ToString("HHmmss");
        }

        private void ClearFabricInputs()
        {
            txtFabricName.Clear();
            txtFabricWidth.Clear();
            txtFabricPrice.Clear();
            txtFabricColor.Clear();
            comboBoxMakers.SelectedIndex = -1;
        }

        private class ApiResponse<T>
        {
            public bool Success { get; set; }
            public string Message { get; set; } = string.Empty;
            public T Data { get; set; }
        }

        private class AdminFabricCatalogItem
        {
            public int Id { get; set; }
            public string FabricNumber { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public int ManufacturerId { get; set; }
            public string ManufacturerName { get; set; } = string.Empty;
            public decimal Width { get; set; }
            public decimal PricePerMeter { get; set; }
            public string Color { get; set; } = string.Empty;
        }

        private class AdminManufacturerItem
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Country { get; set; } = string.Empty;
        }

        private class CreateFabricRequest
        {
            public string FabricNumber { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public int ManufacturerId { get; set; }
            public decimal Width { get; set; }
            public decimal PricePerMeter { get; set; }
            public string Color { get; set; } = string.Empty;
        }

        private class CreateFabricResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; } = string.Empty;
            public int FabricId { get; set; }
        }

        private class CreateManufacturerRequest
        {
            public string Name { get; set; } = string.Empty;
            public string Country { get; set; } = string.Empty;
        }

        private class CreateManufacturerResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; } = string.Empty;
            public int ManufacturerId { get; set; }
        }
    }
}