namespace CustomerSupportUI
{
    partial class CreateTicketForm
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
            txtSubject = new TextBox();
            txtDescription = new TextBox();
            cmbPriority = new ComboBox();
            btnSubmit = new Button();
            lblSubject = new Label();
            lblDescription = new Label();
            lblPriority = new Label();
            SuspendLayout();
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(397, 55);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(100, 23);
            txtSubject.TabIndex = 0;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(397, 113);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(172, 47);
            txtDescription.TabIndex = 1;
            // 
            // cmbPriority
            // 
            cmbPriority.FormattingEnabled = true;
            cmbPriority.Items.AddRange(new object[] { "Low", "Medium", "High" });
            cmbPriority.Location = new Point(397, 189);
            cmbPriority.Name = "cmbPriority";
            cmbPriority.Size = new Size(121, 23);
            cmbPriority.TabIndex = 2;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(329, 262);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(75, 23);
            btnSubmit.TabIndex = 3;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Location = new Point(283, 63);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(46, 15);
            lblSubject.TabIndex = 4;
            lblSubject.Text = "Subject";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(262, 116);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(67, 15);
            lblDescription.TabIndex = 5;
            lblDescription.Text = "Description";
            // 
            // lblPriority
            // 
            lblPriority.AutoSize = true;
            lblPriority.Location = new Point(284, 192);
            lblPriority.Name = "lblPriority";
            lblPriority.Size = new Size(45, 15);
            lblPriority.TabIndex = 6;
            lblPriority.Text = "Priority";
            // 
            // CreateTicketForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblPriority);
            Controls.Add(lblDescription);
            Controls.Add(lblSubject);
            Controls.Add(btnSubmit);
            Controls.Add(cmbPriority);
            Controls.Add(txtDescription);
            Controls.Add(txtSubject);
            Name = "CreateTicketForm";
            Text = "CreateTicketForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSubject;
        private TextBox txtDescription;
        private ComboBox cmbPriority;
        private Button btnSubmit;
        private Label lblSubject;
        private Label lblDescription;
        private Label lblPriority;
    }
}