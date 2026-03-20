using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CustomerSupportUI
{
    public partial class CreateTicketForm : Form
    {
        private LoginResponse _user;
        public CreateTicketForm(LoginResponse user)
        {
            InitializeComponent();
            _user = user;
        }

        private async void btnSubmit_Click(object sender, EventArgs e)
        {
            string subject = txtSubject.Text.Trim();
            string description = txtDescription.Text.Trim();
            string priority = cmbPriority.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(subject) || string.IsNullOrEmpty(description) || string.IsNullOrEmpty(priority))
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri("https://localhost:7099/api/");

                    var response = await client.PostAsJsonAsync("tickets/create", new
                    {
                        Subject = subject,
                        Description = description,
                        Priority = priority,
                        CreatedBy = _user.UserId
                    });

                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadAsStringAsync();

                        MessageBox.Show("Ticket Created Successfully");

                        this.Close();
                    }
                    else
                    {
                        var error = await response.Content.ReadAsStringAsync();
                        MessageBox.Show($"Error: {error}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
