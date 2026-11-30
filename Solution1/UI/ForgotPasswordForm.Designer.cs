namespace UI
{
    partial class ForgotPasswordForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.btnCancel = new System.Windows.Forms.Button();
            this.txtCurrentPassword = new System.Windows.Forms.TextBox();
            this.txtNewRecoveryCode = new System.Windows.Forms.TextBox();
            this.txtConfirmRecoveryCode = new System.Windows.Forms.TextBox();
            this.btnSetRecoveryCode = new System.Windows.Forms.Button();
            this.txtRecoveryCode = new System.Windows.Forms.TextBox();
            this.txtNewPassword = new System.Windows.Forms.TextBox();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.btnResetPassword = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(134, 31);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(227, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Forgot Password";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsername.Location = new System.Drawing.Point(29, 70);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(77, 18);
            this.lblUsername.TabIndex = 1;
            this.lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(59, 105);
            this.txtUsername.Multiline = true;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(371, 36);
            this.txtUsername.TabIndex = 2;
            this.txtUsername.Text = "Enter Username";
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnCancel.Location = new System.Drawing.Point(175, 264);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(81, 26);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // txtCurrentPassword
            // 
            this.txtCurrentPassword.Location = new System.Drawing.Point(29, 43);
            this.txtCurrentPassword.Multiline = true;
            this.txtCurrentPassword.Name = "txtCurrentPassword";
            this.txtCurrentPassword.Size = new System.Drawing.Size(371, 36);
            this.txtCurrentPassword.TabIndex = 6;
            this.txtCurrentPassword.Text = "Current Password..";
            // 
            // txtNewRecoveryCode
            // 
            this.txtNewRecoveryCode.Location = new System.Drawing.Point(29, 107);
            this.txtNewRecoveryCode.Multiline = true;
            this.txtNewRecoveryCode.Name = "txtNewRecoveryCode";
            this.txtNewRecoveryCode.Size = new System.Drawing.Size(371, 36);
            this.txtNewRecoveryCode.TabIndex = 7;
            this.txtNewRecoveryCode.Text = "Create Recovery Code";
            // 
            // txtConfirmRecoveryCode
            // 
            this.txtConfirmRecoveryCode.Location = new System.Drawing.Point(31, 171);
            this.txtConfirmRecoveryCode.Multiline = true;
            this.txtConfirmRecoveryCode.Name = "txtConfirmRecoveryCode";
            this.txtConfirmRecoveryCode.Size = new System.Drawing.Size(371, 36);
            this.txtConfirmRecoveryCode.TabIndex = 8;
            this.txtConfirmRecoveryCode.Text = "Confirm Recovery Code";
            // 
            // btnSetRecoveryCode
            // 
            this.btnSetRecoveryCode.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnSetRecoveryCode.Location = new System.Drawing.Point(31, 226);
            this.btnSetRecoveryCode.Name = "btnSetRecoveryCode";
            this.btnSetRecoveryCode.Size = new System.Drawing.Size(369, 36);
            this.btnSetRecoveryCode.TabIndex = 9;
            this.btnSetRecoveryCode.Text = "Set Recovery Code";
            this.btnSetRecoveryCode.UseVisualStyleBackColor = false;
            // 
            // txtRecoveryCode
            // 
            this.txtRecoveryCode.Location = new System.Drawing.Point(29, 39);
            this.txtRecoveryCode.Multiline = true;
            this.txtRecoveryCode.Name = "txtRecoveryCode";
            this.txtRecoveryCode.Size = new System.Drawing.Size(371, 36);
            this.txtRecoveryCode.TabIndex = 11;
            this.txtRecoveryCode.Text = "Recovery Code";
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.Location = new System.Drawing.Point(29, 93);
            this.txtNewPassword.Multiline = true;
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.Size = new System.Drawing.Size(371, 36);
            this.txtNewPassword.TabIndex = 12;
            this.txtNewPassword.Text = "New Password";
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.Location = new System.Drawing.Point(29, 155);
            this.txtConfirmPassword.Multiline = true;
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(371, 36);
            this.txtConfirmPassword.TabIndex = 13;
            this.txtConfirmPassword.Text = "Confirm New Password";
            // 
            // btnResetPassword
            // 
            this.btnResetPassword.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnResetPassword.Location = new System.Drawing.Point(29, 210);
            this.btnResetPassword.Name = "btnResetPassword";
            this.btnResetPassword.Size = new System.Drawing.Size(369, 36);
            this.btnResetPassword.TabIndex = 14;
            this.btnResetPassword.Text = "Reset Password";
            this.btnResetPassword.UseVisualStyleBackColor = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtCurrentPassword);
            this.groupBox1.Controls.Add(this.txtNewRecoveryCode);
            this.groupBox1.Controls.Add(this.txtConfirmRecoveryCode);
            this.groupBox1.Controls.Add(this.btnSetRecoveryCode);
            this.groupBox1.Location = new System.Drawing.Point(21, 147);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(459, 293);
            this.groupBox1.TabIndex = 15;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Set Up Recovery Code";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtRecoveryCode);
            this.groupBox2.Controls.Add(this.txtNewPassword);
            this.groupBox2.Controls.Add(this.btnCancel);
            this.groupBox2.Controls.Add(this.btnResetPassword);
            this.groupBox2.Controls.Add(this.txtConfirmPassword);
            this.groupBox2.Location = new System.Drawing.Point(21, 461);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(459, 296);
            this.groupBox2.TabIndex = 10;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Reset Password";
            // 
            // ForgotPasswordForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(519, 803);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.lblTitle);
            this.Name = "ForgotPasswordForm";
            this.Text = "ForgotPasswordForm";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TextBox txtCurrentPassword;
        private System.Windows.Forms.TextBox txtNewRecoveryCode;
        private System.Windows.Forms.TextBox txtConfirmRecoveryCode;
        private System.Windows.Forms.Button btnSetRecoveryCode;
        private System.Windows.Forms.TextBox txtRecoveryCode;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Button btnResetPassword;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}