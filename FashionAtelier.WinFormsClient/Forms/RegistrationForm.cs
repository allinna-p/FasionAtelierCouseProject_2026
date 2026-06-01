using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FashionAtelier.WinFormsClient.Forms
{
    public partial class RegistrationForm : Form
    {
        private const string ApiBaseUrl = "http://localhost:5000";
        private static readonly HttpClient httpClient = new HttpClient();

        public RegistrationForm()
        {
            InitializeComponent();
        }

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            await RegisterAsync();
        }

        private async Task RegisterAsync()
        {
            string fullName = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string login = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Будь ласка, заповніть всі поля.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                var request = new RegisterRequest
                {
                    FullName = fullName,
                    Phone = phone,
                    Email = email,
                    Login = login,
                    Password = password
                };

                string requestJson = JsonConvert.SerializeObject(request);

                using (StringContent content = new StringContent(requestJson, Encoding.UTF8, "application/json"))
                {
                    string url = $"{ApiBaseUrl}/api/Auth/register";

                    HttpResponseMessage httpResponse = await httpClient.PostAsync(url, content);
                    string responseJson = await httpResponse.Content.ReadAsStringAsync();

                    RegisterResponse response =
                        JsonConvert.DeserializeObject<RegisterResponse>(responseJson);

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

                    LoginForm loginForm = new LoginForm();
                    loginForm.Show();

                    Close();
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
                    $"Сталася помилка під час реєстрації: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void linkToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();

            Close();
        }

        private void RegistrationForm_Load(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
        }

        private class RegisterRequest
        {
            public string FullName { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Login { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }

        private class RegisterResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; } = string.Empty;

            public int UserId { get; set; }
            public int ClientId { get; set; }
        }
    }
}