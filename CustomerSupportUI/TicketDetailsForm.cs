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
    public partial class TicketDetailsForm : Form
    {
        private int _ticketId;
        private LoginResponse _user;
        public TicketDetailsForm(int ticketId, LoginResponse user)
        {
            InitializeComponent();
            _ticketId = ticketId;
            _user = user;
        }

        private async void TicketDetailsForm_Load(object sender, EventArgs e)
        {
            await LoadTicketDetails();
            await LoadComments();
            await LoadHistory();
            await LoadAdmins();

            // Hide admin controls if user
            if (_user.Role != "Admin")
            {
                cmbAssignTo.Visible = false;
                cmbStatus.Visible = false;
                btnAssign.Visible = false;
                btnUpdateStatus.Visible = false;
            }
        }

        private async Task LoadTicketDetails()
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7099/api/");

                var response = await client.GetAsync($"tickets/{_ticketId}");

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content
                        .ReadFromJsonAsync<ApiResponse<Ticket>>();

                    var t = result.data;

                    lblTicketNumber.Text = t.TicketNumber;
                    lblSubject.Text = t.Subject;
                    lblDescription.Text = t.Description;
                    lblPriority.Text = t.Priority;
                    lblStatus.Text = t.Status;
                    lblCreatedDate.Text = t.CreatedDate.ToString();
                    lblAssignedTo.Text = t.AssignedTo?.ToString() ?? "Not Assigned";

                    ApplyBusinessRules(t.Status);
                }
            }
        }

        private async Task LoadComments()
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7099/api/");

                var response = await client.GetAsync($"tickets/comments/{_ticketId}");

                var result = await response.Content
                    .ReadFromJsonAsync<ApiResponse<List<CommentResponse>>>();

                dgvComments.DataSource = result.data;
            }
        }

        private async Task LoadHistory()
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7099/api/");

                var response = await client.GetAsync($"tickets/ticket-history/{_ticketId}");

                var result = await response.Content
                    .ReadFromJsonAsync<ApiResponse<List<TicketHistoryResponse>>>();

                dgvHistory.DataSource = result.data;
            }
        }

        private async void btnAssign_Click(object sender, EventArgs e)
        {
            try
            {
                int adminId = Convert.ToInt32(cmbAssignTo.SelectedValue);

                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri("https://localhost:7099/api/");

                    var response = await client.PutAsync(
                        $"tickets/assign?ticketId={_ticketId}&adminId={adminId}", null);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Assigned successfully");

                        await LoadTicketDetails();
                        await LoadHistory();
                    }
                    else
                    {
                        MessageBox.Show("Assign failed");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private async void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            try
            {
                string status = cmbStatus.Text;

                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri("https://localhost:7099/api/");

                    var response = await client.PutAsync(
                        $"tickets/update-status?ticketId={_ticketId}&status={status}&userId={_user.UserId}", null);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Status updated");

                        await LoadTicketDetails();
                        await LoadHistory();
                    }
                    else
                    {
                        MessageBox.Show("Update failed");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnAddComment_Click(object sender, EventArgs e)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri("https://localhost:7099/api/");

                    var response = await client.PostAsJsonAsync("tickets/addcomment", new
                    {
                        TicketId = _ticketId,
                        CommentText = txtComment.Text,
                        CommentedBy = _user.UserId
                    });

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Comment added");

                        txtComment.Clear();
                        await LoadComments();
                    }
                    else
                    {
                        MessageBox.Show("Failed to add comment");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async Task LoadAdmins()
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7099/api/");

                var response = await client.GetAsync("auth/admins");

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content
                        .ReadFromJsonAsync<ApiResponse<List<AdminUser>>>();

                    cmbAssignTo.DataSource = result.data;
                    cmbAssignTo.DisplayMember = "Username"; // what user sees
                    cmbAssignTo.ValueMember = "UserId";     // actual value
                }
            }
        }

        private void ApplyBusinessRules(string status)
        {
            if (status == "Closed")
            {
                cmbAssignTo.Enabled = false;
                cmbStatus.Enabled = false;
                txtComment.Enabled = false;

                btnAssign.Enabled = false;
                btnUpdateStatus.Enabled = false;
                btnAddComment.Enabled = false;
            }
            else if (status == "Open")
            {
                cmbAssignTo.Enabled = true;
                btnAssign.Enabled = true;

                cmbStatus.Enabled = false;
                btnUpdateStatus.Enabled = false;
            }
            else if (status == "In Progress")
            {
                cmbAssignTo.Enabled = false;
                btnAssign.Enabled = false;

                cmbStatus.Enabled = true;
                btnUpdateStatus.Enabled = true;
            }
        }
    }
}
