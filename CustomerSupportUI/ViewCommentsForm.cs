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
    public partial class ViewCommentsForm : Form
    {
        private int _ticketId;
        public ViewCommentsForm(int ticketId)
        {
            InitializeComponent();
            _ticketId = ticketId;
        }

        private async void ViewCommentsForm_Load(object sender, EventArgs e)
        {
            await LoadComments();
        }

        private async Task LoadComments()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri("https://localhost:7099/api/");

                    var response = await client.GetAsync($"tickets/comments/{_ticketId}");

                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content
                            .ReadFromJsonAsync<ApiResponse<List<CommentResponse>>>();

                        dgvComments.DataSource = result.data;
                    }
                    else
                    {
                        MessageBox.Show("Failed to load comments");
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
