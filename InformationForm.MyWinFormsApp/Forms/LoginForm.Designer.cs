namespace InformationForm.MyWinFormsApp
{
    partial class LoginForm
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
            userNameLabel = new Label();
            userNameTextBox = new TextBox();
            loginButton = new Button();
            passwordLabel = new Label();
            passwordTextBox = new TextBox();
            SuspendLayout();
            // 
            // userNameLabel
            // 
            userNameLabel.AutoSize = true;
            userNameLabel.BackColor = Color.Transparent;
            userNameLabel.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            userNameLabel.ForeColor = SystemColors.Info;
            userNameLabel.Location = new Point(139, 174);
            userNameLabel.Name = "userNameLabel";
            userNameLabel.Size = new Size(110, 26);
            userNameLabel.TabIndex = 0;
            userNameLabel.Text = "Username:";
            // 
            // userNameTextBox
            // 
            userNameTextBox.BackColor = Color.FromArgb(223, 213, 196);
            userNameTextBox.BorderStyle = BorderStyle.FixedSingle;
            userNameTextBox.Cursor = Cursors.IBeam;
            userNameTextBox.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            userNameTextBox.ForeColor = SystemColors.ActiveCaptionText;
            userNameTextBox.Location = new Point(277, 174);
            userNameTextBox.Name = "userNameTextBox";
            userNameTextBox.Size = new Size(188, 30);
            userNameTextBox.TabIndex = 1;
            // 
            // loginButton
            // 
            loginButton.BackColor = Color.Transparent;
            loginButton.FlatStyle = FlatStyle.Popup;
            loginButton.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            loginButton.ForeColor = SystemColors.Info;
            loginButton.Location = new Point(139, 315);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(326, 64);
            loginButton.TabIndex = 2;
            loginButton.Text = "Login";
            loginButton.UseVisualStyleBackColor = false;
            loginButton.Click += loginButton_Click;
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.BackColor = Color.Transparent;
            passwordLabel.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            passwordLabel.ForeColor = SystemColors.Info;
            passwordLabel.Location = new Point(139, 250);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(108, 26);
            passwordLabel.TabIndex = 3;
            passwordLabel.Text = "Password:";
            // 
            // passwordTextBox
            // 
            passwordTextBox.BackColor = Color.FromArgb(223, 213, 196);
            passwordTextBox.BorderStyle = BorderStyle.FixedSingle;
            passwordTextBox.Cursor = Cursors.IBeam;
            passwordTextBox.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            passwordTextBox.Location = new Point(277, 250);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(188, 30);
            passwordTextBox.TabIndex = 4;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(223, 213, 196);
            BackgroundImage = Properties.Resources.studentForm_backGround;
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(617, 544);
            Controls.Add(passwordTextBox);
            Controls.Add(passwordLabel);
            Controls.Add(loginButton);
            Controls.Add(userNameTextBox);
            Controls.Add(userNameLabel);
            Cursor = Cursors.Hand;
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "LoginForm";
            Text = "Login";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label userNameLabel;
        private TextBox userNameTextBox;
        private Button loginButton;
        private Label passwordLabel;
        private TextBox passwordTextBox;
    }
}
