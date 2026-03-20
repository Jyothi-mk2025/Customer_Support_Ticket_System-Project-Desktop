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
    public partial class DashboardForm : Form
    {
        private LoginResponse _user;
        public DashboardForm(LoginResponse user)
        {
            InitializeComponent();
            _user = user;

            lblWelcome.Text = $"Welcome {_user.UserId}({_user.Role})";

            LoadTickets();

            if (_user.Role != "Admin")
            {
                btnAssign.Visible = false;
            }
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {

        }

        private async void LoadTickets()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri("https://localhost:7099/api/");

                    string url = $"tickets?userId={_user.UserId}&role={_user.Role}";

                    var response = await client.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadFromJsonAsync<TicketResponse>();

                        dgvTickets.DataSource = result.data;

                        dgvTickets.Columns["TicketId"].HeaderText = "ID";
                        dgvTickets.Columns["TicketNumber"].HeaderText = "Ticket No";
                        dgvTickets.Columns["Subject"].HeaderText = "Subject";
                        dgvTickets.Columns["Priority"].HeaderText = "Priority";
                        dgvTickets.Columns["Status"].HeaderText = "Status";
                        dgvTickets.Columns["CreatedDate"].HeaderText = "Created Date";
                        dgvTickets.Columns["CreatedBy"].Visible = false;
                        dgvTickets.Columns["AssignedTo"].HeaderText = "Assigned To";
                        dgvTickets.Columns["CreatedDate"].DefaultCellStyle.Format = "dd-MM-yyyy HH:mm";
                        dgvTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    }
                    else
                    {
                        MessageBox.Show("Failed to load tickets");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLoadTickets_Click(object sender, EventArgs e)
        {
            LoadTickets();
        }

        private void btnCreateTicket_Click(object sender, EventArgs e)
        {
            CreateTicketForm form = new CreateTicketForm(_user);
            form.ShowDialog();

            LoadTickets();
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            if (dgvTickets.CurrentRow == null)
            {
                MessageBox.Show("Please select a ticket");
                return;
            }

            int ticketId = Convert.ToInt32(dgvTickets.CurrentRow.Cells["TicketId"].Value);

            AssignForm form = new AssignForm(ticketId, _user.UserId);
            form.ShowDialog();

            LoadTickets();
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (dgvTickets.CurrentRow == null)
            {
                MessageBox.Show("Please select a ticket");
                return;
            }

            int ticketId = Convert.ToInt32(dgvTickets.CurrentRow.Cells["TicketId"].Value);

            UpdateStatusForm form = new UpdateStatusForm(ticketId, _user.UserId);
            form.ShowDialog();

            LoadTickets();
        }

        private void btnAddComment_Click(object sender, EventArgs e)
        {
            if (dgvTickets.CurrentRow == null)
            {
                MessageBox.Show("Please select a ticket");
                return;
            }

            int ticketId = Convert.ToInt32(dgvTickets.CurrentRow.Cells["TicketId"].Value);

            AddCommentForm form = new AddCommentForm(ticketId, _user.UserId);
            form.ShowDialog();

            LoadTickets();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            if (dgvTickets.CurrentRow == null)
            {
                MessageBox.Show("Please select a ticket");
                return;
            }

            int ticketId = Convert.ToInt32(dgvTickets.CurrentRow.Cells["TicketId"].Value);

            TicketHistoryForm form = new TicketHistoryForm(ticketId);
            form.ShowDialog();

        }

        private void btnViewComments_Click(object sender, EventArgs e)
        {
            if (dgvTickets.CurrentRow == null)
            {
                MessageBox.Show("Please select a ticket");
                return;
            }

            int ticketId = Convert.ToInt32(dgvTickets.CurrentRow.Cells["TicketId"].Value);

            ViewCommentsForm form = new ViewCommentsForm(ticketId);
            form.ShowDialog();
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if(dgvTickets.CurrentRow == null)
            {
                MessageBox.Show("Please Select a ticket");
                return;
            }

            int ticketId = Convert.ToInt32(dgvTickets.CurrentRow.Cells["TicketId"].Value);
           
            TicketDetailsForm form = new TicketDetailsForm(ticketId, _user);
            form.ShowDialog();
        }
    }
}
