namespace NETFLIX
{
    partial class LogIn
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
            panel1 = new Panel();
            PremiumSignUpButton = new Button();
            EmailTextBox = new TextBox();
            SignUpButton = new Button();
            UserSignInButton = new Button();
            AdminLoginButton = new Button();
            label4 = new Label();
            PasswordTextBox = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            ExitButton = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaptionText;
            panel1.Controls.Add(PremiumSignUpButton);
            panel1.Controls.Add(EmailTextBox);
            panel1.Controls.Add(SignUpButton);
            panel1.Controls.Add(UserSignInButton);
            panel1.Controls.Add(AdminLoginButton);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(PasswordTextBox);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(544, 156);
            panel1.Name = "panel1";
            panel1.Size = new Size(358, 341);
            panel1.TabIndex = 0;
            // 
            // PremiumSignUpButton
            // 
            PremiumSignUpButton.BackColor = Color.Gold;
            PremiumSignUpButton.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            PremiumSignUpButton.ForeColor = Color.Black;
            PremiumSignUpButton.Location = new Point(173, 275);
            PremiumSignUpButton.Name = "PremiumSignUpButton";
            PremiumSignUpButton.Size = new Size(134, 41);
            PremiumSignUpButton.TabIndex = 12;
            PremiumSignUpButton.Text = "Premium SignUp";
            PremiumSignUpButton.UseVisualStyleBackColor = false;
            PremiumSignUpButton.Click += PremiumSignUpButton_Click;
            // 
            // EmailTextBox
            // 
            EmailTextBox.Location = new Point(21, 77);
            EmailTextBox.Name = "EmailTextBox";
            EmailTextBox.Size = new Size(286, 27);
            EmailTextBox.TabIndex = 10;
            // 
            // SignUpButton
            // 
            SignUpButton.BackColor = Color.FromArgb(0, 192, 0);
            SignUpButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SignUpButton.ForeColor = Color.White;
            SignUpButton.Location = new Point(21, 275);
            SignUpButton.Name = "SignUpButton";
            SignUpButton.Size = new Size(134, 41);
            SignUpButton.TabIndex = 8;
            SignUpButton.Text = "SignUp";
            SignUpButton.UseVisualStyleBackColor = false;
            SignUpButton.Click += SignUpButton_Click;
            // 
            // UserSignInButton
            // 
            UserSignInButton.BackColor = Color.Red;
            UserSignInButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            UserSignInButton.ForeColor = Color.White;
            UserSignInButton.Location = new Point(173, 176);
            UserSignInButton.Name = "UserSignInButton";
            UserSignInButton.Size = new Size(134, 41);
            UserSignInButton.TabIndex = 7;
            UserSignInButton.Text = "User SignIn";
            UserSignInButton.UseVisualStyleBackColor = false;
            UserSignInButton.Click += UserSignInButton_Click;
            // 
            // AdminLoginButton
            // 
            AdminLoginButton.BackColor = Color.Red;
            AdminLoginButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AdminLoginButton.ForeColor = Color.White;
            AdminLoginButton.Location = new Point(21, 176);
            AdminLoginButton.Name = "AdminLoginButton";
            AdminLoginButton.Size = new Size(134, 41);
            AdminLoginButton.TabIndex = 6;
            AdminLoginButton.Text = "Admin SignIn";
            AdminLoginButton.UseVisualStyleBackColor = false;
            AdminLoginButton.Click += AdminLoginButton_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(21, 233);
            label4.Name = "label4";
            label4.Size = new Size(273, 20);
            label4.TabIndex = 5;
            label4.Text = "Not have an Account?     Sign Up Now";
            // 
            // PasswordTextBox
            // 
            PasswordTextBox.Location = new Point(21, 130);
            PasswordTextBox.Name = "PasswordTextBox";
            PasswordTextBox.PasswordChar = '*';
            PasswordTextBox.Size = new Size(286, 27);
            PasswordTextBox.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(21, 107);
            label3.Name = "label3";
            label3.Size = new Size(76, 20);
            label3.TabIndex = 2;
            label3.Text = "Password";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(21, 43);
            label2.Name = "label2";
            label2.Size = new Size(47, 20);
            label2.TabIndex = 1;
            label2.Text = "Email";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(136, 10);
            label1.Name = "label1";
            label1.Size = new Size(66, 25);
            label1.TabIndex = 0;
            label1.Text = "SignIn";
            // 
            // ExitButton
            // 
            ExitButton.BackColor = Color.Red;
            ExitButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ExitButton.ForeColor = Color.Black;
            ExitButton.Location = new Point(1215, 651);
            ExitButton.Name = "ExitButton";
            ExitButton.Size = new Size(97, 36);
            ExitButton.TabIndex = 1;
            ExitButton.Text = "EXIT";
            ExitButton.UseVisualStyleBackColor = false;
            ExitButton.Click += ExitButton_Click;
            // 
            // LogIn
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Netflix_Background;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1345, 713);
            Controls.Add(ExitButton);
            Controls.Add(panel1);
            Name = "LogIn";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LogIn";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label4;
        private TextBox PasswordTextBox;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button SignUpButton;
        private Button UserSignInButton;
        private Button AdminLoginButton;
        private Button ExitButton;
        private TextBox EmailTextBox;
        private Button PremiumSignUpButton;
    }
}