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
    public partial class TicketHistoryForm : Form
    {
        private int _ticketId;
        public TicketHistoryForm(int ticketId)
        {
            InitializeComponent();
            _ticketId = ticketId;
        }

        private async void TicketHistoryForm_Load(object sender, EventArgs e)
        {
            await LoadHistory();
        }

        private async Task LoadHistory()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri("https://localhost:7099/api/");

                    var response = await client.GetAsync($"tickets/ticket-history/{_ticketId}");

                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadFromJsonAsync<ApiResponse<List<TicketHistoryResponse>>>();

                        dgvHistory.DataSource = result.data;
                    }
                    else
                    {
                        MessageBox.Show("Failed to load history");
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
