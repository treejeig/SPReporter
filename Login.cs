using SPReporter.DataAccess;
using SPReporter.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static SPReporter.Helpers.StaticValuesAndHelpers;

namespace SPReporter
{
    public partial class Login : Form
    {
        LoginFormController _loginFormController = new LoginFormController();
        public Login()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(userNameTextBox.Text) || string.IsNullOrEmpty(passwordTextBox.Text))
            {
                loginInformationLabel.Text = _loginInformationUserNameOrPasswordEmptyText;
            }
            else
            {
                LoginUserModel loginUserModel = new LoginUserModel
                {
                    Username = userNameTextBox.Text,
                    Password = passwordTextBox.Text,
                };

                if (_loginFormController.IsAuthorizedUser(loginUserModel))
                {
                    loginInformationLabel.Text = _loginInformationLoginSuccessText;
                    Home home = new Home();
                    this.Hide();
                    home.Closed += (s, args) => this.Close();
                    home.Show();
                }

                else
                {
                    loginInformationLabel.Text = _loginInformationLoginFailedText;
                }
            }
        }

        private void PasswordTextBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter)
            {
                LoginButton_Click(sender, e);
            }
        }
    }
}
