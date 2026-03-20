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
    public partial class AddCommentForm : Form
    {
        private int _ticketId;
        private int _userId;
        public AddCommentForm(int ticketId, int userId)
        {
            InitializeComponent();
            _ticketId = ticketId;
            _userId = userId;
        }

        private void AddCommentForm_Load(object sender, EventArgs e)
        {

        }

        private async void btnSubmit_Click(object sender, EventArgs e)
        {
            string comment = txtComment.Text.Trim();

            if (string.IsNullOrEmpty(comment))
            {
                MessageBox.Show("Please enter  comment");
                return;
            }

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri("https://localhost:7099/api/");

                    var response = await client.PostAsJsonAsync("tickets/addcomment", new
                    {
                        TicketId = _ticketId,
                        CommentText = comment,
                        CommentedBy = _userId
                    });

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Comment Added Successfully");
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
