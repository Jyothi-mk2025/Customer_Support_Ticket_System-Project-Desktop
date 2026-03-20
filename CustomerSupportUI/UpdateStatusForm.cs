using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CustomerSupportUI
{
    public partial class UpdateStatusForm : Form
    {
        private int _ticketId;
        private int _userId;
        public UpdateStatusForm(int ticketId, int userId)
        {
            InitializeComponent();
            _ticketId = ticketId;
            _userId = userId;
        }

        private void UpdateStatusForm_Load(object sender, EventArgs e)
        {

        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            string status = cmbStatus.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(status))
            {
                MessageBox.Show("Please select status");
                return;
            }

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri("https://localhost:7099/api/");

                    string url = $"tickets/update-status?ticketId={_ticketId}&status={status}&userId={_userId}";

                    var response = await client.PutAsync(url, null);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Status Updated Successfully");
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
