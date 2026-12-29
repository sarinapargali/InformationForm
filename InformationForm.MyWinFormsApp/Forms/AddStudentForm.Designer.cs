namespace InformationForm.MyWinFormsApp.Forms
{
    partial class AddStudentForm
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
            firstNameLabel = new Label();
            lastNameLabel = new Label();
            nationalCodeLabel = new Label();
            phoneNumberLabel = new Label();
            firstNameTextBox = new TextBox();
            phoneNumberTextBox = new TextBox();
            nationalCodeTextBox = new TextBox();
            lastNameTextBox = new TextBox();
            searchStudentButton = new Button();
            addStudentButton = new Button();
            studentDataGridView = new DataGridView();
            showByMockButton = new Button();
            ((System.ComponentModel.ISupportInitialize)studentDataGridView).BeginInit();
            SuspendLayout();
            // 
            // firstNameLabel
            // 
            firstNameLabel.AutoSize = true;
            firstNameLabel.Location = new Point(121, 103);
            firstNameLabel.Name = "firstNameLabel";
            firstNameLabel.Size = new Size(80, 20);
            firstNameLabel.TabIndex = 0;
            firstNameLabel.Text = "First name:";
            // 
            // lastNameLabel
            // 
            lastNameLabel.AutoSize = true;
            lastNameLabel.Location = new Point(121, 145);
            lastNameLabel.Name = "lastNameLabel";
            lastNameLabel.Size = new Size(79, 20);
            lastNameLabel.TabIndex = 1;
            lastNameLabel.Text = "Last name:";
            // 
            // nationalCodeLabel
            // 
            nationalCodeLabel.AutoSize = true;
            nationalCodeLabel.Location = new Point(121, 226);
            nationalCodeLabel.Name = "nationalCodeLabel";
            nationalCodeLabel.Size = new Size(108, 20);
            nationalCodeLabel.TabIndex = 2;
            nationalCodeLabel.Text = "National Code:";
            // 
            // phoneNumberLabel
            // 
            phoneNumberLabel.AutoSize = true;
            phoneNumberLabel.Location = new Point(121, 184);
            phoneNumberLabel.Name = "phoneNumberLabel";
            phoneNumberLabel.Size = new Size(108, 20);
            phoneNumberLabel.TabIndex = 3;
            phoneNumberLabel.Text = "Phone Number";
            // 
            // firstNameTextBox
            // 
            firstNameTextBox.Location = new Point(269, 96);
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.Size = new Size(198, 27);
            firstNameTextBox.TabIndex = 4;
            // 
            // phoneNumberTextBox
            // 
            phoneNumberTextBox.Location = new Point(269, 181);
            phoneNumberTextBox.Name = "phoneNumberTextBox";
            phoneNumberTextBox.Size = new Size(198, 27);
            phoneNumberTextBox.TabIndex = 5;
            // 
            // nationalCodeTextBox
            // 
            nationalCodeTextBox.Location = new Point(269, 223);
            nationalCodeTextBox.Name = "nationalCodeTextBox";
            nationalCodeTextBox.Size = new Size(198, 27);
            nationalCodeTextBox.TabIndex = 6;
            // 
            // lastNameTextBox
            // 
            lastNameTextBox.Location = new Point(269, 138);
            lastNameTextBox.Name = "lastNameTextBox";
            lastNameTextBox.Size = new Size(198, 27);
            lastNameTextBox.TabIndex = 7;
            // 
            // searchStudentButton
            // 
            searchStudentButton.Location = new Point(121, 275);
            searchStudentButton.Name = "searchStudentButton";
            searchStudentButton.Size = new Size(346, 55);
            searchStudentButton.TabIndex = 8;
            searchStudentButton.Text = "Search Student";
            searchStudentButton.UseVisualStyleBackColor = true;
            // 
            // addStudentButton
            // 
            addStudentButton.Location = new Point(121, 336);
            addStudentButton.Name = "addStudentButton";
            addStudentButton.Size = new Size(346, 53);
            addStudentButton.TabIndex = 9;
            addStudentButton.Text = "Add Student";
            addStudentButton.UseVisualStyleBackColor = true;
            addStudentButton.Click += addStudentButton_Click;
            // 
            // studentDataGridView
            // 
            studentDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            studentDataGridView.Location = new Point(603, 61);
            studentDataGridView.Name = "studentDataGridView";
            studentDataGridView.RowHeadersWidth = 51;
            studentDataGridView.Size = new Size(622, 427);
            studentDataGridView.TabIndex = 10;
            // 
            // showByMockButton
            // 
            showByMockButton.Location = new Point(121, 395);
            showByMockButton.Name = "showByMockButton";
            showByMockButton.Size = new Size(346, 55);
            showByMockButton.TabIndex = 11;
            showByMockButton.Text = "Show Mock Data";
            showByMockButton.UseVisualStyleBackColor = true;
            showByMockButton.Click += showByMockButton_Click;
            // 
            // AddStudentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.studentForm_backGround;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1307, 700);
            Controls.Add(showByMockButton);
            Controls.Add(studentDataGridView);
            Controls.Add(addStudentButton);
            Controls.Add(searchStudentButton);
            Controls.Add(lastNameTextBox);
            Controls.Add(nationalCodeTextBox);
            Controls.Add(phoneNumberTextBox);
            Controls.Add(firstNameTextBox);
            Controls.Add(phoneNumberLabel);
            Controls.Add(nationalCodeLabel);
            Controls.Add(lastNameLabel);
            Controls.Add(firstNameLabel);
            Name = "AddStudentForm";
            Text = "AddStudentForm";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)studentDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label firstNameLabel;
        private Label lastNameLabel;
        private Label nationalCodeLabel;
        private Label phoneNumberLabel;
        private TextBox firstNameTextBox;
        private TextBox phoneNumberTextBox;
        private TextBox nationalCodeTextBox;
        private TextBox lastNameTextBox;
        private Button searchStudentButton;
        private Button addStudentButton;
        private DataGridView studentDataGridView;
        private Button showByMockButton;
    }
}