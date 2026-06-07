using System;
using System.Drawing;
using System.Windows.Forms;
using MasterAssemblySystem.BLL.Services;
using MasterAssemblySystem.Helpers;
using MasterAssemblySystem.UI.Forms;

namespace MasterAssemblySystem.UI.Forms
{
    public partial class LoginForm : Form
    {
        private AuthService _authService;

        public LoginForm()
        {
            InitializeComponent();
            _authService = new AuthService();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = _authService.Authenticate(login, password);

            if (result.Success)
            {
                this.Hide();
                if (result.Role == "admin")
                {
                    var mainForm = new MainFormAdmin(result.UserId, result.UserFio);
                    mainForm.ShowDialog();
                }
                else
                {
                    var mainForm = new MainFormMaster(result.UserId, result.UserFio);
                    mainForm.ShowDialog();
                }
                this.Close();
            }
            else
            {
                MessageBox.Show(result.Message, "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}