using BUS;
using DTO;
using GUI;
using Siticone.Desktop.UI.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class fLogin : Form
    {
        private const string UsernamePlaceholder = "Nhập tên đăng nhập hoặc mã độc giả";
        private const string PasswordPlaceholder = "Nhập mật khẩu";
        private bool isFormShown = false;

        public fLogin()
        {
            InitializeComponent();
            this.Shown += (s, e) => isFormShown = true;
            AttachPlaceholderEvents(txtUsername, UsernamePlaceholder);
            AttachPlaceholderEvents(txtUserpwd, PasswordPlaceholder);
        }

        private void AttachPlaceholderEvents(SiticoneTextBox box, string placeholder)
        {
            box.MouseDown += (s, e) => HidePlaceholder(box);
            box.Enter += (s, e) =>
            {
                if (isFormShown) HidePlaceholder(box);
            };
            box.Leave += (s, e) => RestorePlaceholderIfEmpty(box, placeholder);
        }

        private void HidePlaceholder(SiticoneTextBox box)
        {
            if (box.PlaceholderText != "")
            {
                box.PlaceholderText = "";
                box.Invalidate(true);
                box.Update();
            }
        }

        private void RestorePlaceholderIfEmpty(SiticoneTextBox box, string placeholder)
        {
            if (string.IsNullOrEmpty(box.Text) && box.PlaceholderText != placeholder)
            {
                box.PlaceholderText = placeholder;
                box.Invalidate(true);
                box.Update();
            }
        }

        private void HandleTextChangedPlaceholder(SiticoneTextBox box, string placeholder)
        {
            if (!string.IsNullOrEmpty(box.Text))
            {
                box.PlaceholderText = "";
            }
            else if (!box.Focused)
            {
                box.PlaceholderText = placeholder;
            }
            if (box.Text.Length <= 1)
            {
                box.Invalidate(true);
                box.Update();
            }
        }

        private void resetTextboxs()
        {
            txtUsername.Clear();
            txtUserpwd.Clear();
            txtUsername.Focus();
        }

        private void butLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string userpwd = txtUserpwd.Text;
            BUSLogin bLogin = new BUSLogin();
            int id = bLogin.checkValidLogin(username, userpwd);
            if (id != -1)
            {
                MessageBox.Show("Đăng nhập thành công!\nChào mừng " + username + "!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                var user = BUSNguoiDung.Instance.GetNguoiDungById(id);
                bool isDG = false;
                foreach (var cn in user.NHOMNGUOIDUNG.CHUCNANGs)
                {
                    if (cn.TenChucNang == "DG") { isDG = true; break; }
                }
                this.Hide();
                if (isDG)
                {
                    var f = new fHome(id);
                    f.ShowDialog();
                }
                else
                {
                    var f = new fManager(id);
                    f.ShowDialog();
                }
                this.resetTextboxs();
                this.Show();
            }
            else
            {
                MessageBox.Show("Tài khoản hoặc mật khẩu không đúng!", "Thông báo", MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                this.resetTextboxs();
            }
        }

        private void siticonePictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            HandleTextChangedPlaceholder(txtUsername, UsernamePlaceholder);
        }

        private void txtUserpwd_TextChanged(object sender, EventArgs e)
        {
            HandleTextChangedPlaceholder(txtUserpwd, PasswordPlaceholder);
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtUserpwd.UseSystemPasswordChar = !chkShowPassword.Checked;
            txtUserpwd.PasswordChar = '\0';
        }
    }
}
