namespace CustomerSupportUI
{
    partial class UpdateStatusForm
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
            lblSelectStatus = new Label();
            cmbStatus = new ComboBox();
            btnUpdate = new Button();
            SuspendLayout();
            // 
            // lblSelectStatus
            // 
            lblSelectStatus.AutoSize = true;
            lblSelectStatus.Location = new Point(245, 58);
            lblSelectStatus.Name = "lblSelectStatus";
            lblSelectStatus.Size = new Size(73, 15);
            lblSelectStatus.TabIndex = 0;
            lblSelectStatus.Text = "Select Status";
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "In Process", "Closed" });
            cmbStatus.Location = new Point(370, 58);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(121, 23);
            cmbStatus.TabIndex = 1;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(310, 162);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // UpdateStatusForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnUpdate);
            Controls.Add(cmbStatus);
            Controls.Add(lblSelectStatus);
            Name = "UpdateStatusForm";
            Text = "UpdateStatusForm";
            Load += UpdateStatusForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSelectStatus;
        private ComboBox cmbStatus;
        private Button btnUpdate;
    }
}