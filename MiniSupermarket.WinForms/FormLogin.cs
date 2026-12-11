using System.Drawing;

namespace MiniSupermarket.WinForms
{
    public sealed class FormLogin : Form
    {
        private readonly TextBox _txtUser = new();
        private readonly TextBox _txtPass = new();
        private readonly Button _btnLogin = new();

        public FormLogin()
        {
            Text = "??ng nh?p h? th?ng";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(420, 230);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var lblUser = new Label { Text = "Tài kho?n:", AutoSize = true, Location = new Point(35, 40) };
            _txtUser.Location = new Point(140, 35);
            _txtUser.Size = new Size(230, 27);

            var lblPass = new Label { Text = "M?t kh?u:", AutoSize = true, Location = new Point(35, 85) };
            _txtPass.Location = new Point(140, 80);
            _txtPass.Size = new Size(230, 27);
            _txtPass.UseSystemPasswordChar = true;

            _btnLogin.Text = "??ng nh?p h? th?ng";
            _btnLogin.Location = new Point(140, 135);
            _btnLogin.Size = new Size(230, 38);
            _btnLogin.Click += BtnLogin_Click;

            Controls.AddRange(new Control[] { lblUser, _txtUser, lblPass, _txtPass, _btnLogin });
            AcceptButton = _btnLogin;
        }

        private async void BtnLogin_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtUser.Text) || string.IsNullOrWhiteSpace(_txtPass.Text))
            {
                MessageBox.Show("Vui lòng nh?p ??y ?? tài kho?n và m?t kh?u!", "C?nh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _btnLogin.Enabled = false;
                var success = await ApiClientService.LoginAsync(_txtUser.Text.Trim(), _txtPass.Text);

                if (!success)
                {
                    MessageBox.Show("Sai tài kho?n ho?c m?t kh?u!", "??ng nh?p th?t b?i", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Hide();
                using var mainForm = new FormMain();
                mainForm.ShowDialog();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không th? k?t n?i ??n API: {ex.Message}", "L?i h? th?ng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _btnLogin.Enabled = true;
            }
        }
    }
}
