using InformationForm.MyWinFormsApp.Forms;

namespace InformationForm.MyWinFormsApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Hello!");
        }


        private void loginButton_Click(object sender, EventArgs e)
        {
            string userName = userNameTextBox.Text;
            string password = passwordTextBox.Text;
            if (userName.ToLower().Trim() == "admin" && password.ToLower().Trim() == "1234")
            {
                LayoutForm layoutForm = new LayoutForm();
                layoutForm.Show();
            }
            else
            {
                MessageBox.Show("Username or password is wrong.");
                userNameTextBox.Text = string.Empty;
                passwordTextBox.Text = string.Empty;
            }
        }

    }
}
