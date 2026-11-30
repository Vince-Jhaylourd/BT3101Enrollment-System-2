
using BusinessLogic.Repository;
using Model;
using System;
using System.Windows.Forms;

namespace UI
{
    public partial class ForgotPasswordForm : Form
    {
        private readonly UserRepository _userRepository;

        public ForgotPasswordForm()
        {
            InitializeComponent();

            _userRepository = new UserRepository();

            // Connect button events
            btnSetRecoveryCode.Click += btnSetRecoveryCode_Click;
            btnResetPassword.Click += btnResetPassword_Click;
            btnCancel.Click += btnCancel_Click;

            // Mask password and recovery code fields
            txtCurrentPassword.UseSystemPasswordChar = true;
            txtNewRecoveryCode.UseSystemPasswordChar = true;
            txtConfirmRecoveryCode.UseSystemPasswordChar = true;
            txtRecoveryCode.UseSystemPasswordChar = true;
            txtNewPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;
        }

        // SET RECOVERY CODE
        private void btnSetRecoveryCode_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string currentPassword = txtCurrentPassword.Text;
            string recoveryCode = txtNewRecoveryCode.Text;
            string confirmRecoveryCode = txtConfirmRecoveryCode.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(currentPassword) ||
                string.IsNullOrWhiteSpace(recoveryCode) ||
                string.IsNullOrWhiteSpace(confirmRecoveryCode))
            {
                MessageBox.Show("Please complete all recovery setup fields.");
                return;
            }

            if (recoveryCode.Length < 12)
            {
                MessageBox.Show("Recovery code must be at least 12 characters.");
                return;
            }

            if (recoveryCode != confirmRecoveryCode)
            {
                MessageBox.Show("Recovery codes do not match.");
                return;
            }

            User user = _userRepository.Login(username, currentPassword);

            if (user == null)
            {
                MessageBox.Show("Invalid username or current password.");
                return;
            }

            bool saved = _userRepository.SetRecoveryCode(
                username, recoveryCode);

            if (saved)
            {
                MessageBox.Show(
                    "Recovery code successfully created!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtCurrentPassword.Clear();
                txtNewRecoveryCode.Clear();
                txtConfirmRecoveryCode.Clear();
            }
            else
            {
                MessageBox.Show("Unable to save recovery code.");
            }
        }

        // RESET PASSWORD
        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string recoveryCode = txtRecoveryCode.Text;
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(recoveryCode) ||
                string.IsNullOrWhiteSpace(newPassword) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("Please complete all reset password fields.");
                return;
            }

            if (newPassword.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters.");
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            // ResetPassword verifies the recovery code before updating
            bool updated = _userRepository.ResetPassword(
                username, recoveryCode, newPassword);

            if (updated)
            {
                MessageBox.Show(
                    "Password successfully changed!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Close();
            }
            else
            {
                MessageBox.Show("Invalid username or recovery code.");
            }
        }

        // CANCEL
        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
