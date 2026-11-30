
using System;
using System.Windows.Forms;
using BusinessLogic.Repository;
using Model;

namespace UI
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            // Connect Forgot Password link
            lnkForgetPassword.LinkClicked += lnkForgetPassword_LinkClicked;
        }

        // LOGIN
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text;
            string password = txtPassword.Text;

            UserRepository userRepository = new UserRepository();

            User user = userRepository.Login(username, password);

            if (user == null)
            {
                MessageBox.Show("Invalid username or password.");
                return;
            }

            if (user.Role == "Admin")
            {
                AdminLandingPage adminForm = new AdminLandingPage();
                adminForm.Show();
                this.Hide();
            }
            else if (user.Role == "Registrar")
            {
                RegistrarLandingPage registrarForm = new RegistrarLandingPage();
                registrarForm.Show();
                this.Hide();
            }
            else if (user.Role == "Cashier")
            {
                CashierHome cashierForm = new CashierHome();
                cashierForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("User role not recognized.");
            }
        }

        // FORGOT PASSWORD
        private void lnkForgetPassword_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            using (ForgotPasswordForm forgotPasswordForm =
                new ForgotPasswordForm())
            {
                forgotPasswordForm.ShowDialog(this);
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
        }
    }
}
