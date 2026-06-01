using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FashionAtelier.WinFormsClient.Forms
{
    public partial class ManageModelsForm : Form
    {
        private const string ApiBaseUrl = "http://localhost:5000";
        private static readonly HttpClient httpClient = new HttpClient();

        public ManageModelsForm()
        {
            InitializeComponent();
        }

        private async void ManageModelsForm_Load(object sender, EventArgs e)
        {
            ConfigureForm();

            await LoadFabricsAsync();
            await LoadModelsAsync();
        }

        private void ConfigureForm()
        {
            Size = new Size(1200, 650);
            MinimumSize = new Size(900, 500);
            AutoScroll = true;
            FormBorderStyle = FormBorderStyle.Sizable;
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

                comboBoxCatalog.DataSource = response.Data;
                comboBoxCatalog.DisplayMember = "Name";
                comboBoxCatalog.ValueMember = "Id";
                comboBoxCatalog.SelectedIndex = -1;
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

        private async Task LoadModelsAsync()
        {
            try
            {
                string json = await httpClient.GetStringAsync($"{ApiBaseUrl}/api/Admin/models/catalog");

                ApiResponse<List<AdminModelCatalogItem>> response =
                    JsonConvert.DeserializeObject<ApiResponse<List<AdminModelCatalogItem>>>(json);

                if (response == null || !response.Success)
                {
                    MessageBox.Show(
                        response?.Message ?? "Помилка завантаження моделей.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                dataGridViewModels.Columns.Clear();
                dataGridViewModels.AutoGenerateColumns = true;
                dataGridViewModels.DataSource = response.Data;
                dataGridViewModels.RowHeadersVisible = false;
                dataGridViewModels.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                ConfigureDataGridViewColumns();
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
                    $"Помилка завантаження моделей: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridViewColumns()
        {
            if (dataGridViewModels.Columns["Id"] != null)
                dataGridViewModels.Columns["Id"].Visible = false;

            if (dataGridViewModels.Columns["RecommendedFabricId"] != null)
                dataGridViewModels.Columns["RecommendedFabricId"].Visible = false;

            if (dataGridViewModels.Columns["ModelNumber"] != null)
                dataGridViewModels.Columns["ModelNumber"].HeaderText = "Номер";

            if (dataGridViewModels.Columns["Name"] != null)
                dataGridViewModels.Columns["Name"].HeaderText = "Назва моделі";

            if (dataGridViewModels.Columns["RecommendedFabricName"] != null)
                dataGridViewModels.Columns["RecommendedFabricName"].HeaderText = "Рекомендована тканина";

            if (dataGridViewModels.Columns["FabricConsumption"] != null)
                dataGridViewModels.Columns["FabricConsumption"].HeaderText = "Витрата тканини, м";

            if (dataGridViewModels.Columns["SewingPrice"] != null)
                dataGridViewModels.Columns["SewingPrice"].HeaderText = "Вартість пошиття";

            if (dataGridViewModels.Columns["TotalPrice"] != null)
                dataGridViewModels.Columns["TotalPrice"].HeaderText = "Загальна ціна";

            if (dataGridViewModels.Columns["Description"] != null)
                dataGridViewModels.Columns["Description"].HeaderText = "Опис";
        }

        private void AddDeleteButton()
        {
            if (dataGridViewModels.Columns.Contains("DeleteButton"))
                return;

            var deleteButton = new DataGridViewButtonColumn
            {
                Name = "DeleteButton",
                HeaderText = "Видалити",
                Text = "Видалити",
                UseColumnTextForButtonValue = true
            };

            dataGridViewModels.Columns.Add(deleteButton);
        }

        private async void dataGridViewModels_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dataGridViewModels.Columns[e.ColumnIndex].Name != "DeleteButton")
                return;

            int modelId = Convert.ToInt32(dataGridViewModels.Rows[e.RowIndex].Cells["Id"].Value);

            if (ConfirmDeleteModel())
            {
                await DeleteModelAsync(modelId);
            }
        }

        private async Task DeleteModelAsync(int modelId)
        {
            try
            {
                HttpResponseMessage httpResponse =
                    await httpClient.DeleteAsync($"{ApiBaseUrl}/api/Admin/models/{modelId}");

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
                    await LoadModelsAsync();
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
                    $"Помилка видалення моделі: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool ConfirmDeleteModel()
        {
            Form confirmForm = new Form
            {
                Width = 420,
                Height = 180,
                Text = "Підтвердження видалення",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label messageLabel = new Label
            {
                Text = "Ви впевнені, що хочете видалити цю модель?",
                Left = 30,
                Top = 30,
                Width = 350,
                Height = 40
            };

            Button yesButton = new Button
            {
                Text = "Так",
                Left = 90,
                Width = 100,
                Top = 90,
                DialogResult = DialogResult.Yes
            };

            Button noButton = new Button
            {
                Text = "Ні",
                Left = 210,
                Width = 100,
                Top = 90,
                DialogResult = DialogResult.No
            };

            confirmForm.Controls.Add(messageLabel);
            confirmForm.Controls.Add(yesButton);
            confirmForm.Controls.Add(noButton);

            confirmForm.AcceptButton = yesButton;
            confirmForm.CancelButton = noButton;

            return confirmForm.ShowDialog() == DialogResult.Yes;
        }

        private async void btnAddModel_Click(object sender, EventArgs e)
        {
            await AddModelAsync();
        }

        private async Task AddModelAsync()
        {
            try
            {
                if (comboBoxCatalog.SelectedValue == null)
                {
                    MessageBox.Show(
                        "Будь ласка, оберіть рекомендовану тканину.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtModelName.Text))
                {
                    MessageBox.Show(
                        "Вкажіть назву моделі.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtModelCost.Text.Trim(), out decimal sewingPrice))
                {
                    MessageBox.Show(
                        "Вартість пошиття має бути числом.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                var request = new CreateModelRequest
                {
                    ModelNumber = GenerateModelNumber(),
                    Name = txtModelName.Text.Trim(),
                    RecommendedFabricId = Convert.ToInt32(comboBoxCatalog.SelectedValue),

                    // У цій формі поки немає окремого поля для витрати тканини.
                    // Тому залишаємо 1 метр, як було у старій логіці.
                    FabricConsumption = 1,

                    SewingPrice = sewingPrice,
                    Description = "Додано через форму керування моделями"
                };

                string requestJson = JsonConvert.SerializeObject(request);

                using (StringContent content = new StringContent(requestJson, Encoding.UTF8, "application/json"))
                {
                    HttpResponseMessage httpResponse =
                        await httpClient.PostAsync($"{ApiBaseUrl}/api/Admin/models", content);

                    string responseJson = await httpResponse.Content.ReadAsStringAsync();

                    CreateModelResponse response =
                        JsonConvert.DeserializeObject<CreateModelResponse>(responseJson);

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
                        ClearModelInputs();
                        await LoadModelsAsync();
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
                    $"Помилка додавання моделі: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private string GenerateModelNumber()
        {
            return "M-" + DateTime.Now.ToString("HHmmss");
        }

        private void ClearModelInputs()
        {
            txtModelName.Clear();
            txtModelCost.Clear();
            comboBoxCatalog.SelectedIndex = -1;
        }

        private class ApiResponse<T>
        {
            public bool Success { get; set; }
            public string Message { get; set; } = string.Empty;
            public T Data { get; set; }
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

        private class AdminModelCatalogItem
        {
            public int Id { get; set; }
            public string ModelNumber { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public int RecommendedFabricId { get; set; }
            public string RecommendedFabricName { get; set; } = string.Empty;
            public decimal FabricConsumption { get; set; }
            public decimal SewingPrice { get; set; }
            public decimal TotalPrice { get; set; }
            public string Description { get; set; } = string.Empty;
        }

        private class CreateModelRequest
        {
            public string ModelNumber { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public int RecommendedFabricId { get; set; }
            public decimal FabricConsumption { get; set; }
            public decimal SewingPrice { get; set; }
            public string Description { get; set; } = string.Empty;
        }

        private class CreateModelResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; } = string.Empty;
            public int ModelId { get; set; }
        }
    }
}