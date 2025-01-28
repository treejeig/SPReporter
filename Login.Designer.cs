namespace SPReporter
{
    partial class Login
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
            LoginButton = new Button();
            usernameLabel = new Label();
            passwordLabel = new Label();
            passwordTextBox = new TextBox();
            userNameTextBox = new TextBox();
            loginInformationLabel = new Label();
            SuspendLayout();
            // 
            // LoginButton
            // 
            LoginButton.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            LoginButton.Location = new Point(10, 90);
            LoginButton.Name = "LoginButton";
            LoginButton.Size = new Size(290, 50);
            LoginButton.TabIndex = 2;
            LoginButton.Text = "Giriş Yap";
            LoginButton.UseVisualStyleBackColor = true;
            LoginButton.Click += LoginButton_Click;
            // 
            // usernameLabel
            // 
            usernameLabel.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            usernameLabel.Location = new Point(10, 10);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(100, 20);
            usernameLabel.TabIndex = 3;
            usernameLabel.Text = "Kullanıcı Adı";
            // 
            // passwordLabel
            // 
            passwordLabel.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            passwordLabel.Location = new Point(10, 50);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(100, 20);
            passwordLabel.TabIndex = 4;
            passwordLabel.Text = "Şifre";
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(150, 50);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.PasswordChar = '*';
            passwordTextBox.Size = new Size(150, 23);
            passwordTextBox.TabIndex = 1;
            passwordTextBox.KeyUp += PasswordTextBox_KeyUp;
            // 
            // userNameTextBox
            // 
            userNameTextBox.Location = new Point(150, 10);
            userNameTextBox.Name = "userNameTextBox";
            userNameTextBox.Size = new Size(150, 23);
            userNameTextBox.TabIndex = 0;
            // 
            // loginInformationLabel
            // 
            loginInformationLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            loginInformationLabel.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            loginInformationLabel.Location = new Point(10, 150);
            loginInformationLabel.Name = "loginInformationLabel";
            loginInformationLabel.Size = new Size(290, 50);
            loginInformationLabel.TabIndex = 5;
            loginInformationLabel.Text = "Lüften Giriş Yapınız";
            loginInformationLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(314, 211);
            Controls.Add(loginInformationLabel);
            Controls.Add(userNameTextBox);
            Controls.Add(passwordTextBox);
            Controls.Add(passwordLabel);
            Controls.Add(usernameLabel);
            Controls.Add(LoginButton);
            Name = "Login";
            Text = "SPReporter";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button LoginButton;
        private Label welcomeLabel;
        private Label usernameLabel;
        private Label passwordLabel;
        private TextBox passwordTextBox;
        private TextBox userNameTextBox;
        private Label loginInformationLabel;
    }
}