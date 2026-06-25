namespace Leave_Management_System
{
    partial class EmployeeLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EmployeeLogin));
            btnLoginOnAction = new Button();
            txtPassword = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtId = new TextBox();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            pictureBox2 = new PictureBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            btnAdminLoginOnAction = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // btnLoginOnAction
            // 
            btnLoginOnAction.BackColor = Color.MidnightBlue;
            btnLoginOnAction.FlatStyle = FlatStyle.Popup;
            btnLoginOnAction.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLoginOnAction.ForeColor = Color.White;
            btnLoginOnAction.Location = new Point(416, 331);
            btnLoginOnAction.Margin = new Padding(3, 2, 3, 2);
            btnLoginOnAction.Name = "btnLoginOnAction";
            btnLoginOnAction.Size = new Size(147, 38);
            btnLoginOnAction.TabIndex = 0;
            btnLoginOnAction.Text = "Login";
            btnLoginOnAction.UseVisualStyleBackColor = false;
            btnLoginOnAction.Click += btnLoginOnAction_Click;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(350, 255);
            txtPassword.Margin = new Padding(3, 2, 3, 2);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(281, 23);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.TextChanged += txtPassword_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(354, 229);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 2;
            label1.Text = "Password";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(350, 147);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 4;
            label2.Text = "EMP ID";
            // 
            // txtId
            // 
            txtId.Location = new Point(350, 177);
            txtId.Margin = new Padding(3, 2, 3, 2);
            txtId.Name = "txtId";
            txtId.Size = new Size(281, 23);
            txtId.TabIndex = 3;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(451, 44);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(83, 71);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.MidnightBlue;
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(1, 1);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(307, 438);
            panel1.TabIndex = 6;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(20, 118);
            pictureBox2.Margin = new Padding(3, 2, 3, 2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(254, 222);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 7;
            pictureBox2.TabStop = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 7.20000029F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(86, 409);
            label7.Name = "label7";
            label7.Size = new Size(118, 12);
            label7.TabIndex = 10;
            label7.Text = "grifindolanka@gmail.com";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 7.20000029F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(108, 389);
            label6.Name = "label6";
            label6.Size = new Size(67, 12);
            label6.TabIndex = 9;
            label6.Text = "+11223344556";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 7.20000029F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(108, 369);
            label5.Name = "label5";
            label5.Size = new Size(75, 12);
            label5.TabIndex = 8;
            label5.Text = "Grifindolanka.lk";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(72, 86);
            label4.Name = "label4";
            label4.Size = new Size(152, 15);
            label4.TabIndex = 7;
            label4.Text = "Leave Management System";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(62, 48);
            label3.Name = "label3";
            label3.Size = new Size(164, 30);
            label3.TabIndex = 7;
            label3.Text = "Grifindo Lanka";
            // 
            // btnAdminLoginOnAction
            // 
            btnAdminLoginOnAction.Location = new Point(416, 384);
            btnAdminLoginOnAction.Margin = new Padding(3, 2, 3, 2);
            btnAdminLoginOnAction.Name = "btnAdminLoginOnAction";
            btnAdminLoginOnAction.Size = new Size(147, 22);
            btnAdminLoginOnAction.TabIndex = 7;
            btnAdminLoginOnAction.Text = "are you Admin?";
            btnAdminLoginOnAction.UseVisualStyleBackColor = true;
            btnAdminLoginOnAction.Click += btnAdminLoginOnAction_Click;
            // 
            // EmployeeLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(682, 438);
            Controls.Add(btnAdminLoginOnAction);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            Controls.Add(txtId);
            Controls.Add(label1);
            Controls.Add(txtPassword);
            Controls.Add(btnLoginOnAction);
            Margin = new Padding(3, 2, 3, 2);
            Name = "EmployeeLogin";
            Text = "Login";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLoginOnAction;
        private TextBox txtPassword;
        private Label label1;
        private Label label2;
        private TextBox txtId;
        private PictureBox pictureBox1;
        private Panel panel1;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label7;
        private Label label6;
        private PictureBox pictureBox2;
        private Button btnAdminLoginOnAction;
    }
}
