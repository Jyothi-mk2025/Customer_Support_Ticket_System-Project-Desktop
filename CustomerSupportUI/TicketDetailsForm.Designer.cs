namespace CustomerSupportUI
{
    partial class TicketDetailsForm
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
            lblTicketNumber = new Label();
            lblSubject = new Label();
            lblDescription = new Label();
            lblPriority = new Label();
            lblStatus = new Label();
            lblCreatedDate = new Label();
            lblAssignedTo = new Label();
            dgvComments = new DataGridView();
            dgvHistory = new DataGridView();
            cmbAssignTo = new ComboBox();
            cmbStatus = new ComboBox();
            txtComment = new TextBox();
            btnAssign = new Button();
            btnUpdateStatus = new Button();
            btnAddComment = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvComments).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            SuspendLayout();
            // 
            // lblTicketNumber
            // 
            lblTicketNumber.AutoSize = true;
            lblTicketNumber.Location = new Point(48, 26);
            lblTicketNumber.Name = "lblTicketNumber";
            lblTicketNumber.Size = new Size(38, 15);
            lblTicketNumber.TabIndex = 0;
            lblTicketNumber.Text = "label1";
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Location = new Point(140, 26);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(38, 15);
            lblSubject.TabIndex = 1;
            lblSubject.Text = "label1";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(228, 26);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(38, 15);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "label1";
            // 
            // lblPriority
            // 
            lblPriority.AutoSize = true;
            lblPriority.Location = new Point(320, 26);
            lblPriority.Name = "lblPriority";
            lblPriority.Size = new Size(38, 15);
            lblPriority.TabIndex = 3;
            lblPriority.Text = "label1";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(423, 26);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(38, 15);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "label1";
            // 
            // lblCreatedDate
            // 
            lblCreatedDate.AutoSize = true;
            lblCreatedDate.Location = new Point(519, 26);
            lblCreatedDate.Name = "lblCreatedDate";
            lblCreatedDate.Size = new Size(38, 15);
            lblCreatedDate.TabIndex = 5;
            lblCreatedDate.Text = "label1";
            // 
            // lblAssignedTo
            // 
            lblAssignedTo.AutoSize = true;
            lblAssignedTo.Location = new Point(623, 26);
            lblAssignedTo.Name = "lblAssignedTo";
            lblAssignedTo.Size = new Size(38, 15);
            lblAssignedTo.TabIndex = 6;
            lblAssignedTo.Text = "label1";
            // 
            // dgvComments
            // 
            dgvComments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvComments.Location = new Point(48, 54);
            dgvComments.Name = "dgvComments";
            dgvComments.Size = new Size(708, 150);
            dgvComments.TabIndex = 7;
            // 
            // dgvHistory
            // 
            dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistory.Location = new Point(48, 210);
            dgvHistory.Name = "dgvHistory";
            dgvHistory.Size = new Size(708, 150);
            dgvHistory.TabIndex = 8;
            // 
            // cmbAssignTo
            // 
            cmbAssignTo.FormattingEnabled = true;
            cmbAssignTo.Location = new Point(48, 376);
            cmbAssignTo.Name = "cmbAssignTo";
            cmbAssignTo.Size = new Size(121, 23);
            cmbAssignTo.TabIndex = 9;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "In Process", "Closed" });
            cmbStatus.Location = new Point(175, 376);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(121, 23);
            cmbStatus.TabIndex = 10;
            // 
            // txtComment
            // 
            txtComment.Location = new Point(320, 376);
            txtComment.Multiline = true;
            txtComment.Name = "txtComment";
            txtComment.Size = new Size(195, 23);
            txtComment.TabIndex = 11;
            // 
            // btnAssign
            // 
            btnAssign.Location = new Point(48, 429);
            btnAssign.Name = "btnAssign";
            btnAssign.Size = new Size(93, 23);
            btnAssign.TabIndex = 12;
            btnAssign.Text = "Assign";
            btnAssign.UseVisualStyleBackColor = true;
            btnAssign.Click += btnAssign_Click;
            // 
            // btnUpdateStatus
            // 
            btnUpdateStatus.Location = new Point(340, 429);
            btnUpdateStatus.Name = "btnUpdateStatus";
            btnUpdateStatus.Size = new Size(112, 23);
            btnUpdateStatus.TabIndex = 13;
            btnUpdateStatus.Text = "Update Status";
            btnUpdateStatus.UseVisualStyleBackColor = true;
            btnUpdateStatus.Click += btnUpdateStatus_Click;
            // 
            // btnAddComment
            // 
            btnAddComment.Location = new Point(623, 429);
            btnAddComment.Name = "btnAddComment";
            btnAddComment.Size = new Size(101, 23);
            btnAddComment.TabIndex = 14;
            btnAddComment.Text = "Add Comment";
            btnAddComment.UseVisualStyleBackColor = true;
            btnAddComment.Click += btnAddComment_Click;
            // 
            // TicketDetailsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 498);
            Controls.Add(btnAddComment);
            Controls.Add(btnUpdateStatus);
            Controls.Add(btnAssign);
            Controls.Add(txtComment);
            Controls.Add(cmbStatus);
            Controls.Add(cmbAssignTo);
            Controls.Add(dgvHistory);
            Controls.Add(dgvComments);
            Controls.Add(lblAssignedTo);
            Controls.Add(lblCreatedDate);
            Controls.Add(lblStatus);
            Controls.Add(lblPriority);
            Controls.Add(lblDescription);
            Controls.Add(lblSubject);
            Controls.Add(lblTicketNumber);
            Name = "TicketDetailsForm";
            Text = "TicketDetailsForm";
            Load += TicketDetailsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvComments).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTicketNumber;
        private Label lblSubject;
        private Label lblDescription;
        private Label lblPriority;
        private Label lblStatus;
        private Label lblCreatedDate;
        private Label lblAssignedTo;
        private DataGridView dgvComments;
        private DataGridView dgvHistory;
        private ComboBox cmbAssignTo;
        private ComboBox cmbStatus;
        private TextBox txtComment;
        private Button btnAssign;
        private Button btnUpdateStatus;
        private Button btnAddComment;
    }
}