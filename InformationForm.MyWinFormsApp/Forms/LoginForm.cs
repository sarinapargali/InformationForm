using InformationForm.MyWinFormsApp.Forms;

namespace InformationForm.MyWinFormsApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }
        private void loginButton_Click(object sender, EventArgs e)
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files", "Configs", "logins.txt");
            string[] logins = null;

            if (File.Exists(filePath))
            {
                logins = File.ReadAllLines(filePath);
            }
            else
            {
                MessageBox.Show("System error has occurred.");
                return;
            }
            if (logins is null || logins.Length == 0)
            {
                MessageBox.Show("System error has occurred.");
                return;
            }
            string userName = userNameTextBox.Text;
            string password = passwordTextBox.Text;
            bool succesfullLogin = false;
            for (int i = 0; i < logins.Length; i++)
            {
                var loginRow = logins[i];
                string[] login = loginRow.Split(",");
                if (userName.ToLower().Trim() == login[0] && password.ToLower().Trim() == login[1])
                {
                    succesfullLogin = true;

                }
            }
            if (succesfullLogin)
            {
                LayoutForm layoutForm = new LayoutForm();
                layoutForm.Show();
                return;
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
