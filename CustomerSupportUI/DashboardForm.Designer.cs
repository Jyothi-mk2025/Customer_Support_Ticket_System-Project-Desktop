namespace CustomerSupportUI
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblWelcome = new Label();
            dgvTickets = new DataGridView();
            btnLoadTickets = new Button();
            btnCreateTicket = new Button();
            btnAssign = new Button();
            btnUpdateStatus = new Button();
            btnAddComment = new Button();
            btnHistory = new Button();
            btnViewComments = new Button();
            btnViewDetails = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTickets).BeginInit();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(353, 35);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(57, 15);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome";
            // 
            // dgvTickets
            // 
            dgvTickets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTickets.Location = new Point(40, 104);
            dgvTickets.Name = "dgvTickets";
            dgvTickets.Size = new Size(729, 150);
            dgvTickets.TabIndex = 1;
            // 
            // btnLoadTickets
            // 
            btnLoadTickets.Location = new Point(322, 260);
            btnLoadTickets.Name = "btnLoadTickets";
            btnLoadTickets.Size = new Size(94, 23);
            btnLoadTickets.TabIndex = 2;
            btnLoadTickets.Text = "Load Tickets";
            btnLoadTickets.UseVisualStyleBackColor = true;
            btnLoadTickets.Click += btnLoadTickets_Click;
            // 
            // btnCreateTicket
            // 
            btnCreateTicket.Location = new Point(40, 75);
            btnCreateTicket.Name = "btnCreateTicket";
            btnCreateTicket.Size = new Size(85, 23);
            btnCreateTicket.TabIndex = 3;
            btnCreateTicket.Text = "Create Ticket";
            btnCreateTicket.UseVisualStyleBackColor = true;
            btnCreateTicket.Click += btnCreateTicket_Click;
            // 
            // btnAssign
            // 
            btnAssign.Location = new Point(131, 75);
            btnAssign.Name = "btnAssign";
            btnAssign.Size = new Size(88, 23);
            btnAssign.TabIndex = 4;
            btnAssign.Text = "Assign Ticket";
            btnAssign.UseVisualStyleBackColor = true;
            btnAssign.Click += btnAssign_Click;
            // 
            // btnUpdateStatus
            // 
            btnUpdateStatus.Location = new Point(225, 75);
            btnUpdateStatus.Name = "btnUpdateStatus";
            btnUpdateStatus.Size = new Size(91, 23);
            btnUpdateStatus.TabIndex = 5;
            btnUpdateStatus.Text = "Update Status";
            btnUpdateStatus.UseVisualStyleBackColor = true;
            btnUpdateStatus.Click += btnUpdateStatus_Click;
            // 
            // btnAddComment
            // 
            btnAddComment.Location = new Point(322, 75);
            btnAddComment.Name = "btnAddComment";
            btnAddComment.Size = new Size(99, 23);
            btnAddComment.TabIndex = 6;
            btnAddComment.Text = "Add Comment";
            btnAddComment.UseVisualStyleBackColor = true;
            btnAddComment.Click += btnAddComment_Click;
            // 
            // btnHistory
            // 
            btnHistory.Location = new Point(427, 75);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(85, 23);
            btnHistory.TabIndex = 7;
            btnHistory.Text = "View History";
            btnHistory.UseVisualStyleBackColor = true;
            btnHistory.Click += btnHistory_Click;
            // 
            // btnViewComments
            // 
            btnViewComments.Location = new Point(518, 75);
            btnViewComments.Name = "btnViewComments";
            btnViewComments.Size = new Size(105, 23);
            btnViewComments.TabIndex = 8;
            btnViewComments.Text = "View Comments";
            btnViewComments.UseVisualStyleBackColor = true;
            btnViewComments.Click += btnViewComments_Click;
            // 
            // btnViewDetails
            // 
            btnViewDetails.Location = new Point(629, 75);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(85, 23);
            btnViewDetails.TabIndex = 9;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = true;
            btnViewDetails.Click += btnViewDetails_Click;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnViewDetails);
            Controls.Add(btnViewComments);
            Controls.Add(btnHistory);
            Controls.Add(btnAddComment);
            Controls.Add(btnUpdateStatus);
            Controls.Add(btnAssign);
            Controls.Add(btnCreateTicket);
            Controls.Add(btnLoadTickets);
            Controls.Add(dgvTickets);
            Controls.Add(lblWelcome);
            Name = "DashboardForm";
            Text = "DashboardForm";
            Load += DashboardForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTickets).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private DataGridView dgvTickets;
        private Button btnLoadTickets;
        private Button btnCreateTicket;
        private Button btnAssign;
        private Button btnUpdateStatus;
        private Button btnAddComment;
        private Button btnHistory;
        private Button btnViewComments;
        private Button btnViewDetails;
    }
}