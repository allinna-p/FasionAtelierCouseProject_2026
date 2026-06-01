using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FashionAtelier.WinFormsClient.Forms
{
    public partial class LoginForm : Form
    {
        private const string ApiBaseUrl = "http://localhost:5000";
        private static readonly HttpClient httpClient = new HttpClient();

        public LoginForm()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            await LoginAsync();
        }

        private async Task LoginAsync()
        {
            string login = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Будь ласка, введіть логін і пароль.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                var request = new LoginRequest
                {
                    Login = login,
                    Password = password
                };

                string requestJson = JsonConvert.SerializeObject(request);

                using (StringContent content = new StringContent(requestJson, Encoding.UTF8, "application/json"))
                {
                    string url = $"{ApiBaseUrl}/api/Auth/login";

                    HttpResponseMessage httpResponse = await httpClient.PostAsync(url, content);
                    string responseJson = await httpResponse.Content.ReadAsStringAsync();

                    LoginResponse response =
                        JsonConvert.DeserializeObject<LoginResponse>(responseJson);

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

                    OpenDashboard(response.Role, response.ClientId, response.TailorId);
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
                    $"Сталася помилка під час входу: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void OpenDashboard(string role, int? clientId, int? tailorId)
        {
            if (role == "Client" && clientId.HasValue)
            {
                new ClientDashboard(clientId.Value).Show();
                Hide();
            }
            else if (role == "Admin")
            {
                new AdminDashboard().Show();
                Hide();
            }
            else if (role == "Tailor" && tailorId.HasValue)
            {
                new TailorDashboard(tailorId.Value).Show();
                Hide();
            }
            else
            {
                MessageBox.Show(
                    "Невідома роль або відсутній запис користувача.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
        }

        private void linkToRegistration_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                RegistrationForm registrationForm = new RegistrationForm();
                registrationForm.Show();

                Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка відкриття форми реєстрації: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private class LoginRequest
        {
            public string Login { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }

        private class LoginResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; } = string.Empty;

            public int UserId { get; set; }
            public string Role { get; set; } = string.Empty;

            public int? ClientId { get; set; }
            public int? TailorId { get; set; }
        }
    }
}