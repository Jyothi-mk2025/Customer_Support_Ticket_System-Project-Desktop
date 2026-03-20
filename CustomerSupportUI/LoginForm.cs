using System.Net.Http.Json;

namespace CustomerSupportUI
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter username and password");
                return;
            }

            try
            { 

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7099/api/"); // change if needed

                var response = await client.PostAsJsonAsync("auth/login", new
                {
                    Username = username,
                    PasswordHash = password
                });

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<LoginResponse>();

                        if(result == null)
                        {
                            MessageBox.Show("Unexpected response from server");
                            return;
                        }

                    MessageBox.Show("Login Success");

                    DashboardForm dashboard = new DashboardForm(result);
                    dashboard.Show();

                    this.Hide();
                }
                else
                {
                        var error = await response.Content.ReadAsStringAsync();
                        MessageBox.Show($"Login failed: {error}");
                }
            }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Error:{ex.Message}");
            }
        }
    }
}
