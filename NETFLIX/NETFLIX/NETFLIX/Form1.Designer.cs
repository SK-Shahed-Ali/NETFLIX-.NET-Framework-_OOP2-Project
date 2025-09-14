namespace NETFLIX
{
    partial class RegistrationForm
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
            RegistrationPanel = new Panel();
            Passwordlabel = new Label();
            PasswordTextBox = new TextBox();
            ConfirmButton = new Button();
            DateofBirthLabel = new Label();
            GenderLabel = new Label();
            EmailLabel = new Label();
            SecondNameLabel = new Label();
            FirstNamelabel = new Label();
            DateofBirthDateTimePicker = new DateTimePicker();
            FemaleRadioButton = new RadioButton();
            MaleRadioButton = new RadioButton();
            EmailTextBox = new TextBox();
            LastNameTextBox = new TextBox();
            FirstNameTextBox = new TextBox();
            RegistrationPanel.SuspendLayout();
            SuspendLayout();
            // 
            // RegistrationPanel
            // 
            RegistrationPanel.BackColor = Color.Transparent;
            RegistrationPanel.Controls.Add(Passwordlabel);
            RegistrationPanel.Controls.Add(PasswordTextBox);
            RegistrationPanel.Controls.Add(ConfirmButton);
            RegistrationPanel.Controls.Add(DateofBirthLabel);
            RegistrationPanel.Controls.Add(GenderLabel);
            RegistrationPanel.Controls.Add(EmailLabel);
            RegistrationPanel.Controls.Add(SecondNameLabel);
            RegistrationPanel.Controls.Add(FirstNamelabel);
            RegistrationPanel.Controls.Add(DateofBirthDateTimePicker);
            RegistrationPanel.Controls.Add(FemaleRadioButton);
            RegistrationPanel.Controls.Add(MaleRadioButton);
            RegistrationPanel.Controls.Add(EmailTextBox);
            RegistrationPanel.Controls.Add(LastNameTextBox);
            RegistrationPanel.Controls.Add(FirstNameTextBox);
            RegistrationPanel.ForeColor = SystemColors.ControlLight;
            RegistrationPanel.Location = new Point(481, 144);
            RegistrationPanel.Margin = new Padding(4, 4, 4, 4);
            RegistrationPanel.Name = "RegistrationPanel";
            RegistrationPanel.Size = new Size(871, 602);
            RegistrationPanel.TabIndex = 0;
            // 
            // Passwordlabel
            // 
            Passwordlabel.AutoSize = true;
            Passwordlabel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Passwordlabel.ForeColor = Color.Transparent;
            Passwordlabel.Location = new Point(16, 239);
            Passwordlabel.Margin = new Padding(4, 0, 4, 0);
            Passwordlabel.Name = "Passwordlabel";
            Passwordlabel.Size = new Size(117, 30);
            Passwordlabel.TabIndex = 13;
            Passwordlabel.Text = "Password :";
            // 
            // PasswordTextBox
            // 
            PasswordTextBox.Location = new Point(265, 234);
            PasswordTextBox.Margin = new Padding(4, 4, 4, 4);
            PasswordTextBox.Name = "PasswordTextBox";
            PasswordTextBox.PasswordChar = '*';
            PasswordTextBox.Size = new Size(348, 31);
            PasswordTextBox.TabIndex = 12;
            // 
            // ConfirmButton
            // 
            ConfirmButton.BackColor = Color.White;
            ConfirmButton.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ConfirmButton.ForeColor = SystemColors.ActiveCaptionText;
            ConfirmButton.Location = new Point(381, 478);
            ConfirmButton.Margin = new Padding(4, 4, 4, 4);
            ConfirmButton.Name = "ConfirmButton";
            ConfirmButton.Size = new Size(135, 52);
            ConfirmButton.TabIndex = 11;
            ConfirmButton.Text = "Confirm";
            ConfirmButton.UseVisualStyleBackColor = false;
            ConfirmButton.Click += ConfirmButton_Click;
            // 
            // DateofBirthLabel
            // 
            DateofBirthLabel.AutoSize = true;
            DateofBirthLabel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DateofBirthLabel.ForeColor = Color.Transparent;
            DateofBirthLabel.Location = new Point(22, 372);
            DateofBirthLabel.Margin = new Padding(4, 0, 4, 0);
            DateofBirthLabel.Name = "DateofBirthLabel";
            DateofBirthLabel.Size = new Size(152, 30);
            DateofBirthLabel.TabIndex = 10;
            DateofBirthLabel.Text = "Date of Birth :";
            // 
            // GenderLabel
            // 
            GenderLabel.AutoSize = true;
            GenderLabel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            GenderLabel.ForeColor = Color.Transparent;
            GenderLabel.Location = new Point(22, 299);
            GenderLabel.Margin = new Padding(4, 0, 4, 0);
            GenderLabel.Name = "GenderLabel";
            GenderLabel.Size = new Size(96, 30);
            GenderLabel.TabIndex = 9;
            GenderLabel.Text = "Gender :";
            // 
            // EmailLabel
            // 
            EmailLabel.AutoSize = true;
            EmailLabel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            EmailLabel.ForeColor = Color.Transparent;
            EmailLabel.Location = new Point(22, 169);
            EmailLabel.Margin = new Padding(4, 0, 4, 0);
            EmailLabel.Name = "EmailLabel";
            EmailLabel.Size = new Size(78, 30);
            EmailLabel.TabIndex = 8;
            EmailLabel.Text = "Email :";
            // 
            // SecondNameLabel
            // 
            SecondNameLabel.AutoSize = true;
            SecondNameLabel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SecondNameLabel.ForeColor = Color.Transparent;
            SecondNameLabel.Location = new Point(16, 101);
            SecondNameLabel.Margin = new Padding(4, 0, 4, 0);
            SecondNameLabel.Name = "SecondNameLabel";
            SecondNameLabel.Size = new Size(161, 30);
            SecondNameLabel.TabIndex = 7;
            SecondNameLabel.Text = "Second Name :";
            // 
            // FirstNamelabel
            // 
            FirstNamelabel.AutoSize = true;
            FirstNamelabel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FirstNamelabel.ForeColor = Color.Transparent;
            FirstNamelabel.Location = new Point(22, 31);
            FirstNamelabel.Margin = new Padding(4, 0, 4, 0);
            FirstNamelabel.Name = "FirstNamelabel";
            FirstNamelabel.Size = new Size(131, 30);
            FirstNamelabel.TabIndex = 6;
            FirstNamelabel.Text = "First Name :";
            // 
            // DateofBirthDateTimePicker
            // 
            DateofBirthDateTimePicker.Location = new Point(265, 369);
            DateofBirthDateTimePicker.Margin = new Padding(4, 4, 4, 4);
            DateofBirthDateTimePicker.Name = "DateofBirthDateTimePicker";
            DateofBirthDateTimePicker.Size = new Size(348, 31);
            DateofBirthDateTimePicker.TabIndex = 5;
            // 
            // FemaleRadioButton
            // 
            FemaleRadioButton.AutoSize = true;
            FemaleRadioButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FemaleRadioButton.ForeColor = Color.Transparent;
            FemaleRadioButton.Location = new Point(416, 298);
            FemaleRadioButton.Margin = new Padding(4, 4, 4, 4);
            FemaleRadioButton.Name = "FemaleRadioButton";
            FemaleRadioButton.Size = new Size(97, 29);
            FemaleRadioButton.TabIndex = 4;
            FemaleRadioButton.TabStop = true;
            FemaleRadioButton.Text = "Female";
            FemaleRadioButton.UseVisualStyleBackColor = true;
            // 
            // MaleRadioButton
            // 
            MaleRadioButton.AutoSize = true;
            MaleRadioButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            MaleRadioButton.ForeColor = Color.Transparent;
            MaleRadioButton.Location = new Point(265, 298);
            MaleRadioButton.Margin = new Padding(4, 4, 4, 4);
            MaleRadioButton.Name = "MaleRadioButton";
            MaleRadioButton.Size = new Size(79, 29);
            MaleRadioButton.TabIndex = 3;
            MaleRadioButton.TabStop = true;
            MaleRadioButton.Text = "Male";
            MaleRadioButton.UseVisualStyleBackColor = true;
            // 
            // EmailTextBox
            // 
            EmailTextBox.Location = new Point(265, 169);
            EmailTextBox.Margin = new Padding(4, 4, 4, 4);
            EmailTextBox.Name = "EmailTextBox";
            EmailTextBox.Size = new Size(348, 31);
            EmailTextBox.TabIndex = 2;
            // 
            // LastNameTextBox
            // 
            LastNameTextBox.Location = new Point(265, 96);
            LastNameTextBox.Margin = new Padding(4, 4, 4, 4);
            LastNameTextBox.Name = "LastNameTextBox";
            LastNameTextBox.Size = new Size(348, 31);
            LastNameTextBox.TabIndex = 1;
            // 
            // FirstNameTextBox
            // 
            FirstNameTextBox.Location = new Point(265, 26);
            FirstNameTextBox.Margin = new Padding(4, 4, 4, 4);
            FirstNameTextBox.Name = "FirstNameTextBox";
            FirstNameTextBox.Size = new Size(348, 31);
            FirstNameTextBox.TabIndex = 0;
            // 
            // RegistrationForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Netflix_Background;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1681, 891);
            Controls.Add(RegistrationPanel);
            Margin = new Padding(4, 4, 4, 4);
            Name = "RegistrationForm";
            Text = "Registration Form";
            RegistrationPanel.ResumeLayout(false);
            RegistrationPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel RegistrationPanel;
        private TextBox FirstNameTextBox;
        private TextBox EmailTextBox;
        private TextBox LastNameTextBox;
        private RadioButton MaleRadioButton;
        private Label FirstNamelabel;
        private DateTimePicker DateofBirthDateTimePicker;
        private RadioButton FemaleRadioButton;
        private Button ConfirmButton;
        private Label DateofBirthLabel;
        private Label GenderLabel;
        private Label EmailLabel;
        private Label SecondNameLabel;
        private Label Passwordlabel;
        private TextBox PasswordTextBox;
    }
}
