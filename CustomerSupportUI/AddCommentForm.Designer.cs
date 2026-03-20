namespace CustomerSupportUI
{
    partial class AddCommentForm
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
            lblComment = new Label();
            txtComment = new TextBox();
            btnSubmit = new Button();
            SuspendLayout();
            // 
            // lblComment
            // 
            lblComment.AutoSize = true;
            lblComment.Location = new Point(238, 63);
            lblComment.Name = "lblComment";
            lblComment.Size = new Size(91, 15);
            lblComment.TabIndex = 0;
            lblComment.Text = "Enter Comment";
            // 
            // txtComment
            // 
            txtComment.Location = new Point(411, 60);
            txtComment.Multiline = true;
            txtComment.Name = "txtComment";
            txtComment.Size = new Size(267, 74);
            txtComment.TabIndex = 1;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(347, 206);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(75, 23);
            btnSubmit.TabIndex = 2;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // AddCommentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSubmit);
            Controls.Add(txtComment);
            Controls.Add(lblComment);
            Name = "AddCommentForm";
            Text = "AddCommentForm";
            Load += AddCommentForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblComment;
        private TextBox txtComment;
        private Button btnSubmit;
    }
}