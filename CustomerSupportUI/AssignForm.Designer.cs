namespace CustomerSupportUI
{
    partial class AssignForm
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
            label1 = new Label();
            btnAssign = new Button();
            txtAdminId = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(223, 71);
            label1.Name = "label1";
            label1.Size = new Size(115, 15);
            label1.TabIndex = 0;
            label1.Text = "Enter Admin/User ID";
            // 
            // btnAssign
            // 
            btnAssign.Location = new Point(326, 155);
            btnAssign.Name = "btnAssign";
            btnAssign.Size = new Size(75, 23);
            btnAssign.TabIndex = 1;
            btnAssign.Text = "Assign";
            btnAssign.UseVisualStyleBackColor = true;
            btnAssign.Click += btnAssign_Click;
            // 
            // txtAdminId
            // 
            txtAdminId.Location = new Point(398, 71);
            txtAdminId.Name = "txtAdminId";
            txtAdminId.Size = new Size(100, 23);
            txtAdminId.TabIndex = 2;
            // 
            // AssignForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtAdminId);
            Controls.Add(btnAssign);
            Controls.Add(label1);
            Name = "AssignForm";
            Text = "AssignForm";
            Load += AssignForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnAssign;
        private TextBox txtAdminId;
    }
}