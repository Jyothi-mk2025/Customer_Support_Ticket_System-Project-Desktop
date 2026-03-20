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
    public partial class AssignForm : Form
    {
        private int _ticketId;
        private int _currentUserId;
        public AssignForm(int ticketId, int currentUserId)
        {
            InitializeComponent();
            _ticketId = ticketId;
            _currentUserId = currentUserId;
        }

        private void AssignForm_Load(object sender, EventArgs e)
        {

        }

        private async void btnAssign_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtAdminId.Text, out int adminId))
            {
                MessageBox.Show("Enter valid Admin ID");
                return;
            }

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri("https://localhost:7099/api/");

                    string url = $"tickets/assign?ticketId={_ticketId}&adminId={adminId}";

                    var response = await client.PutAsync(url, null);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Ticket Assigned Successfully");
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
